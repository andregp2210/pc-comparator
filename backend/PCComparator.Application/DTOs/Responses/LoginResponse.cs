namespace PCComparator.Application.DTOs.Responses;

public record LoginResponse(
    string Token,
    UserResponse User,
    DateTime ExpiresAt
);

public record UserResponse(
    int Id,
    string Email,
    string Role,
    string Name
);
