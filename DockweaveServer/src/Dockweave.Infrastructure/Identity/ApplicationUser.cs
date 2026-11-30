using Dockweave.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Dockweave.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    public DateTime? TermsAcceptedAt { get; set; }
    public DateTime? PrivacyPolicyAcceptedAt { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public DateTime? ConfirmationEmailSentAtUtc { get; set; }
}
