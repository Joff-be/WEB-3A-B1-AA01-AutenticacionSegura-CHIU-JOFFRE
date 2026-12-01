using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace AA01_AutenticacionSegura.Models;
public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)] public string FullName { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
