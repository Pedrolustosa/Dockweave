using Dockweave.Domain.Constants;
using FluentValidation;

namespace Dockweave.Application.Roles.Commands;

public sealed class UpdateRolePermissionsCommandValidator : AbstractValidator<UpdateRolePermissionsCommand>
{
    public UpdateRolePermissionsCommandValidator()
    {
        RuleFor(x => x.RoleName).NotEmpty().MaximumLength(256);

        RuleFor(x => x.Permissions).NotNull();

        RuleForEach(x => x.Permissions)
            .Must(p => AppPermissions.All.Contains(p))
            .WithMessage("invalid_permission")
            .When(x => x.Permissions is not null);
    }
}
