using Domain.Dtos;
using Domain.Entities;
using Domain.Responses;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class BorrowService(ApplicationDbContext context) : IBorrowService
{
    public async Task<ApiResponse<string>> BorrowAsync(BorrowDto dto)
    {
        var member = await context.Members.FindAsync(dto.MemberId);
        if (member == null)
            return ApiResponse<string>.Fail("Member not found");

        var book = await context.Books.FindAsync(dto.BookId);
        if (book == null)
            return ApiResponse<string>.Fail("Book not found");

        if (!book.IsAvailable)
            return ApiResponse<string>.Fail("Book is not available");

        var record = new BorrowRecord
        {
            MemberId = dto.MemberId,
            BookId = dto.BookId,
            BorrowDate = DateTime.UtcNow,
            ReturnDate = null
        };

        book.IsAvailable = false;

        await context.BorrowRecords.AddAsync(record);
        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Book borrowed successfully");
    }

    public async Task<ApiResponse<string>> ReturnAsync(ReturnDto dto)
    {
        var record = await context.BorrowRecords
            .Include(x => x.Book)
            .FirstOrDefaultAsync(x => x.Id == dto.BorrowRecordId);

        if (record == null)
            return ApiResponse<string>.Fail("Borrow record not found");

        if (record.ReturnDate != null)
            return ApiResponse<string>.Fail("Book already returned");

        record.ReturnDate = DateTime.UtcNow;
        record.Book.IsAvailable = true;

        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Book returned successfully");
    }

    public async Task<ApiResponse<List<BorrowRecordDto>>> GetBorrowedAsync()
    {
        var data = await context.BorrowRecords
            .Include(x => x.Member)
            .Include(x => x.Book)
            .Where(x => x.ReturnDate == null)
            .Select(x => new BorrowRecordDto
            {
                Id = x.Id,
                MemberName = x.Member.FullName,
                BookTitle = x.Book.Title,
                BorrowDate = x.BorrowDate,
                ReturnDate = x.ReturnDate
            }).ToListAsync();

        return ApiResponse<List<BorrowRecordDto>>.Success(data);
    }

    public async Task<ApiResponse<List<BorrowRecordDto>>> GetOverdueAsync()
    {
        var data = await context.BorrowRecords
            .Include(x => x.Member)
            .Include(x => x.Book)
            .Where(x => x.ReturnDate == null &&
                        x.BorrowDate.AddDays(14) < DateTime.UtcNow)
            .Select(x => new BorrowRecordDto
            {
                Id = x.Id,
                MemberName = x.Member.FullName,
                BookTitle = x.Book.Title,
                BorrowDate = x.BorrowDate,
                ReturnDate = x.ReturnDate
            }).ToListAsync();

        return ApiResponse<List<BorrowRecordDto>>.Success(data);
    }
}