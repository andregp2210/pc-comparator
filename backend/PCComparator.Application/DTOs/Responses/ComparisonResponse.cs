namespace PCComparator.Application.DTOs.Responses;

public record ComparisonResponse(
    int Equipment1Id,
    int Equipment2Id,
    ComparisonBreakdownResponse Breakdown,
    OverallScoresResponse OverallScores,
    int Winner,
    string Recommendation
);

public record OverallScoresResponse(
    decimal Equipment1,
    decimal Equipment2
);
