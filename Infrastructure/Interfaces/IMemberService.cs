using Domain.Dtos;
using Domain.Responses;

namespace Infrastructure.Interfaces;

public interface IMemberService
{
    Task<ApiResponse<List<MemberDto>>> GetAllAsync();
    Task<ApiResponse<MemberDto>> GetByIdAsync(int id);
    Task<ApiResponse<string>> CreateAsync(CreateMemberDto dto);
    Task<ApiResponse<string>> UpdateAsync(int id, UpdateMemberDto dto);
    Task<ApiResponse<string>> DeleteAsync(int id);
}