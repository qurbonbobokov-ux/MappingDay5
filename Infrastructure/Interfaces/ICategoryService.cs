using Domain.Dtos;
using Domain.Responses;

namespace Infrastructure.Interfaces;

public interface ICategoryService
{
    Task<ApiResponse<List<CategoryDto>>> GetAllAsync();
    Task<ApiResponse<CategoryDto>> GetByIdAsync(int id);
    Task<ApiResponse<string>> CreateAsync(CreateCategoryDto dto);
    Task<ApiResponse<string>> UpdateAsync(int id, UpdateCategoryDto dto);
    Task<ApiResponse<string>> DeleteAsync(int id);
}