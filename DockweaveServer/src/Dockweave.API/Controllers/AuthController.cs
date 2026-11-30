using Dockweave.API.Contracts.Requests.Auth;
using Dockweave.API.Contracts.Requests.Profile;
using Dockweave.API.Contracts.Responses.Auth;
using Dockweave.API.Contracts.Responses.Profile;
using Dockweave.API.Mappings;
using Dockweave.Application.Auth.Commands;
using Dockweave.Application.Common.Exceptions;
using Dockweave.Application.Interfaces;
using Dockweave.Application.Interfaces.Messaging;
using Dockweave.Application.Users.Commands;
using Dockweave.Application.Users.Queries;
using Dockweave.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Dockweave.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IDispatcher dispatcher, ILoginAttemptLimiter loginLimiter) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        await dispatcher.Send(
            new RegisterCommand(
                request.Email,
                request.Password,
                request.DisplayName,
                request.DateOfBirth,
                request.PhoneNumber,
                request.TermsAccepted),
            cancellationToken);

        var response = new RegisterResponse(request.Email.Trim().ToLowerInvariant(), true);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var email = request.Email ?? string.Empty;

        var attempt = loginLimiter.Acquire(ipAddress, email);
        if (!attempt.IsAllowed)
        {
            throw new TooManyRequestsException(attempt.RetryAfterSeconds);
        }

        var result = await dispatcher.Send(new LoginCommand(request.Email!, request.Password), cancellationToken);
        loginLimiter.Reset(ipAddress, email);

        return Ok(result.ToResponse());
    }

    [HttpPost("confirm-email")]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest request, CancellationToken cancellationToken)
    {
        await dispatcher.Send(new ConfirmEmailCommand(request.UserId, request.Token), cancellationToken);
        return NoContent();
    }

    [HttpPost("resend-confirmation")]
    [AllowAnonymous]
    [EnableRateLimiting("resend")]
    public async Task<IActionResult> ResendConfirmation([FromBody] ResendConfirmationRequest request, CancellationToken cancellationToken)
    {
        await dispatcher.Send(new ResendConfirmationCommand(request.Email), cancellationToken);
        return Accepted();
    }

    [HttpGet("me")]
    [Authorize(Policy = AppPermissions.ProfileView)]
    public async Task<ActionResult<UserProfileResponse>> GetMe(CancellationToken cancellationToken)
    {
        var profile = await dispatcher.Send(new GetMeQuery(), cancellationToken);
        return Ok(profile.ToResponse());
    }

    [HttpPut("me")]
    [Authorize(Policy = AppPermissions.ProfileUpdate)]
    public async Task<ActionResult<UserProfileResponse>> UpdateMe([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var profile = await dispatcher.Send(
            new UpdateMeCommand(
                request.DisplayName,
                request.DateOfBirth,
                request.PhoneNumber,
                request.ProfilePictureUrl,
                request.Address?.ToDto()),
            cancellationToken);

        return Ok(profile.ToResponse());
    }
}
