using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models;

public class RegisterRequest
{
    [Required] public string Name { get; set; } = "";
    [Required] public DateTime DateOfBirth { get; set; }
    [Required] public string Designation { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(6)] public string Password { get; set; } = "";
}

public class LoginRequest
{
    [Required] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}
