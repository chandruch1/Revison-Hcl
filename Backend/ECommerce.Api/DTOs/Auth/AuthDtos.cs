using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Auth;

/// <summary>Registration request.</summary>
public sealed record RegisterRequest
{
    [Required, MaxLength(100)] public required string Name { get; init; }
    [Required, EmailAddress, MaxLength(256)] public required string Email { get; init; }
    [Required, MinLength(8), MaxLength(100)] public required string Password { get; init; }
}

/// <summary>Login request.</summary>
public sealed record LoginRequest
{
    [Required, EmailAddress] public required string Email { get; init; }
    [Required] public required string Password { get; init; }
}

/// <summary>Authenticated user and JWT response.</summary>
public sealed record AuthResponse(int UserId, string Name, string Email, string Role, string Token, DateTimeOffset ExpiresAt);
