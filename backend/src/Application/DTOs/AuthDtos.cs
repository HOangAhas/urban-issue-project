namespace UrbanIssue.Application.DTOs;

public record RegisterRequest(string FullName, string Email, string Password, string? PhoneNumber);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string AccessToken, string RefreshToken, string FullName, string Role);
