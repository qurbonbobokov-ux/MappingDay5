using Domain.Dtos;
using Domain.Responses;

namespace Infrastructure.Interfaces;

public interface IAuthorService
{
    Task<ApiResponse<List<AuthorDto>>> GetAllAuthorsAsync();
    Task<ApiResponse<AuthorDto>> GetAuthorByIdAsync(int id);
    Task<ApiResponse<string>> CreateAuthorAsync(CreateAuthorDto dto);
    Task<ApiResponse<string>> UpdateAuthorAsync(int id, UpdateAuthorDto dto);
    Task<ApiResponse<string>> DeleteAuthorAsync(int id);
}