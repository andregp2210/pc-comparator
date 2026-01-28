namespace PCComparator.Application.DTOs.Requests;

public record ComparisonRequest(
    int Equipment1Id,
    int Equipment2Id
);
