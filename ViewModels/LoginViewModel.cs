using System.ComponentModel.DataAnnotations;

namespace FSD_Assignment2.ViewModels;

public class LoginViewModel
{
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), StringLength(1024)]
    public string Password { get; set; } = string.Empty;
}
