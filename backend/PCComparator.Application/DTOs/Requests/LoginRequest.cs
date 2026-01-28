namespace PCComparator.Application.DTOs.Requests;

public record LoginRequest(
    string Email,
    string Password
);
