using Domain.Dtos;
using Domain.Responses;

namespace Infrastructure.Interfaces;

public interface IBorrowService
{
    Task<ApiResponse<string>> BorrowAsync(BorrowDto dto);
    Task<ApiResponse<string>> ReturnAsync(ReturnDto dto);

    Task<ApiResponse<List<BorrowRecordDto>>> GetBorrowedAsync();
    Task<ApiResponse<List<BorrowRecordDto>>> GetOverdueAsync();
}