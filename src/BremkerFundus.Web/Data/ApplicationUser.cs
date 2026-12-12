using BremkerFundus.Core.Domain;
using Microsoft.AspNetCore.Identity;

namespace BremkerFundus.Web.Data
{
    public sealed class ApplicationUser : IdentityUser
    {
        public bool IsActive { get; set; } = true;
        public bool MustChangePassword { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; }
        public string? CreatedById { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }
}
