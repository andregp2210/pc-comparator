using PCComparator.Application.DTOs.Requests;
using PCComparator.Application.DTOs.Responses;

namespace PCComparator.Application.Interfaces;

public interface IEquipmentService
{
    Task<PagedResponse<EquipmentResponse>> GetAllAsync(EquipmentFilterRequest filter);
    Task<EquipmentResponse> GetByIdAsync(int id);
    Task<EquipmentResponse> CreateAsync(CreateEquipmentRequest request);
    Task<EquipmentResponse> UpdateAsync(int id, UpdateEquipmentRequest request);
    Task DeleteAsync(int id);
}
