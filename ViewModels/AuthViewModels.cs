using System.ComponentModel.DataAnnotations;

namespace PISMS_Project.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Please enter your username and password")]
    public string Username { get; set; } = string.Empty;
    [Required(ErrorMessage = "Please enter your username and password"), DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
}

public class ChangePasswordViewModel
{
    [Required, DataType(DataType.Password)] public string CurrentPassword { get; set; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)] public string NewPassword { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), Compare(nameof(NewPassword))] public string ConfirmPassword { get; set; } = string.Empty;
}
