using PCComparator.Application.DTOs.Requests;
using PCComparator.Application.DTOs.Responses;

namespace PCComparator.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
}
