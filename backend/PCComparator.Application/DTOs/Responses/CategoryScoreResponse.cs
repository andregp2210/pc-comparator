namespace PCComparator.Application.DTOs.Responses;

public record CategoryScoreResponse(
    decimal Equipment1Score,
    decimal Equipment2Score,
    int Winner,
    string Difference
);
