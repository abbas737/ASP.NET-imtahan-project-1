namespace ASP.NET_16_TaskFlow_with_ownership.DTOs;

public class RegisterRequestDto
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string ConfirmedPassword { get; set; } = string.Empty;
}
