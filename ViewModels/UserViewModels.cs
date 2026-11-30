using System.ComponentModel.DataAnnotations;

namespace PISMS_Project.ViewModels;

public class UserFormViewModel
{
    public string? Id { get; set; }
    [Required, StringLength(100)] public string Username { get; set; } = string.Empty;
    [Required, StringLength(120)] public string FullName { get; set; } = string.Empty;
    [Required] public string Role { get; set; } = "CASHIER";
    public bool IsActive { get; set; } = true;
    [StringLength(100, MinimumLength = 8), DataType(DataType.Password)] public string? Password { get; set; }
}
