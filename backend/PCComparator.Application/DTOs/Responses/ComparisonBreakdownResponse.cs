namespace PCComparator.Application.DTOs.Responses;

public record ComparisonBreakdownResponse(
    CategoryScoreResponse RAM,
    CategoryScoreResponse Storage,
    CategoryScoreResponse Weight,
    CategoryScoreResponse USBPorts,
    CategoryScoreResponse PSU
);
