using Domain.Dtos;
using Domain.Responses;

namespace Infrastructure.Interfaces;

public interface IBookService
{
    Task<ApiResponse<List<BookDto>>> GetAllAsync();
    Task<ApiResponse<BookDto>> GetByIdAsync(int id);
    Task<ApiResponse<string>> CreateAsync(CreateBookDto dto);
    Task<ApiResponse<string>> UpdateAsync(int id, UpdateBookDto dto);
    Task<ApiResponse<string>> DeleteAsync(int id);

    Task<ApiResponse<string>> AssignCategories(int bookId, List<int> categoryIds);
}