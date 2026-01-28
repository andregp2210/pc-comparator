using PCComparator.Application.DTOs.Requests;
using PCComparator.Application.DTOs.Responses;

namespace PCComparator.Application.Interfaces;

public interface IComparisonService
{
    Task<ComparisonResponse> CompareAsync(ComparisonRequest request);
}
