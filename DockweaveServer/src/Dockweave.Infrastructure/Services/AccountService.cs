using System.Text;
using Dockweave.Application.Auth.Dtos;
using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Common.Models;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Settings;
using Dockweave.Domain.Constants;
using Dockweave.Domain.Enums;
using Dockweave.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace Dockweave.Infrastructure.Services;

public sealed class AccountService(
    UserManager<ApplicationUser> userManager,
    PermissionResolver permissionResolver,
    ITokenService tokenService,
    IEmailSender emailSender,
    IEmailTemplateRenderer templateRenderer,
    IOptions<ClientSettings> clientOptions,
    IOptions<AccountSettings> accountOptions,
    ProjectSettings project,
    TimeProvider timeProvider) : IAccountService
{
    public async Task RegisterAsync(RegisterAccountDto dto, CancellationToken cancellationToken)
    {
        if (await userManager.FindByEmailAsync(dto.Email) is not null)
        {
            throw new ConflictException("email_already_registered");
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = dto.Email,
            Email = dto.Email,
            EmailConfirmed = false,
            DisplayName = dto.DisplayName,
            DateOfBirth = dto.DateOfBirth,
            PhoneNumber = dto.PhoneNumber,
            Status = UserStatus.Active,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            TermsAcceptedAt = now,
            PrivacyPolicyAcceptedAt = now
        };

        (await userManager.CreateAsync(user, dto.Password)).ThrowIfFailed();
        (await userManager.AddToRoleAsync(user, AppRoles.User)).ThrowIfFailed();

        await SendConfirmationAsync(user, "account-confirmation", "Confirme seu e-mail", cancellationToken);
    }

    public async Task<AuthResultDto> LoginAsync(string email, string password, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(email) ?? throw new UnauthorizedException("invalid_credentials");

        if (await userManager.IsLockedOutAsync(user))
        {
            throw new ForbiddenException("account_locked");
        }

        if (!await userManager.CheckPasswordAsync(user, password))
        {
            await userManager.AccessFailedAsync(user);
            if (await userManager.IsLockedOutAsync(user))
            {
                throw new ForbiddenException("account_locked");
            }

            throw new UnauthorizedException("invalid_credentials");
        }

        if (!user.EmailConfirmed)
        {
            throw new ForbiddenException("email_not_confirmed");
        }

        if (user.Status != UserStatus.Active)
        {
            throw new ForbiddenException("user_inactive");
        }

        await userManager.ResetAccessFailedCountAsync(user);

        var roles = (await userManager.GetRolesAsync(user)).ToList();
        var permissions = await permissionResolver.GetPermissionsAsync(roles);
        var authUser = new AuthUserDto(user.Id, user.Email!, user.DisplayName, user.DateOfBirth, roles, permissions);
        var token = tokenService.CreateToken(authUser);

        return new AuthResultDto(token.Token, token.ExpiresAtUtc, authUser);
    }

    public async Task ConfirmEmailAsync(Guid userId, string token, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(userId.ToString())
            ?? throw new BadRequestException("invalid_confirmation_token");

        if (user.EmailConfirmed)
        {
            return;
        }

        string decoded;
        try
        {
            decoded = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
        }
        catch (FormatException)
        {
            throw new BadRequestException("invalid_confirmation_token");
        }

        var result = await userManager.ConfirmEmailAsync(user, decoded);
        if (!result.Succeeded)
        {
            throw new BadRequestException("invalid_confirmation_token");
        }
    }

    public async Task ResendConfirmationAsync(string email, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null || user.EmailConfirmed || user.Status != UserStatus.Active)
        {
            return;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var minInterval = TimeSpan.FromSeconds(accountOptions.Value.ResendMinIntervalSeconds);
        if (user.ConfirmationEmailSentAtUtc is { } last && now - last < minInterval)
        {
            return;
        }

        await SendConfirmationAsync(user, "resend-confirmation", "Novo link de confirmação", cancellationToken);
    }

    private async Task SendConfirmationAsync(ApplicationUser user, string template, string subject, CancellationToken cancellationToken)
    {
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var encoded = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var url = $"{clientOptions.Value.BaseUrl.TrimEnd('/')}/confirm-email?userId={user.Id}&token={encoded}";

        var body = templateRenderer.Render(template, new Dictionary<string, string>
        {
            ["DisplayName"] = user.DisplayName,
            ["ConfirmationUrl"] = url,
            ["ProjectName"] = project.Name
        });

        await emailSender.SendAsync(new EmailMessage(user.Email!, $"{project.Name} - {subject}", body, url), cancellationToken);

        user.ConfirmationEmailSentAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        await userManager.UpdateAsync(user);
    }
}
