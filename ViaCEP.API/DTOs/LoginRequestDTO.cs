using System.ComponentModel.DataAnnotations;

namespace ViaCEP.API.DTOs;

public class LoginRequestDTO
{
    [Required(ErrorMessage = "Username is required")]
    public string? Username { get; set; }

    [Required(ErrorMessage = "Password is required")]
    public string? Password { get; set; }
}
