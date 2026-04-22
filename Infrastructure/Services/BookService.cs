using Domain.Dtos;
using Domain.Entities;
using Domain.Responses;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class BookService(ApplicationDbContext context) : IBookService
{
    public async Task<ApiResponse<List<BookDto>>> GetAllAsync()
    {
        var data = await context.Books
            .Include(b => b.Author)
            .Include(b => b.Categories)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                PublishedYear = b.PublishedYear,
                AuthorName = b.Author.FullName,
                Categories = b.Categories.Select(c => c.Name).ToList(),
                IsAvailable = b.IsAvailable
            }).ToListAsync();

        return ApiResponse<List<BookDto>>.Success(data);
    }

    public async Task<ApiResponse<BookDto>> GetByIdAsync(int id)
    {
        var b = await context.Books
            .Include(x => x.Author)
            .Include(x => x.Categories)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (b == null)
            return ApiResponse<BookDto>.Fail("Not found");

        return ApiResponse<BookDto>.Success(new BookDto
        {
            Id = b.Id,
            Title = b.Title,
            PublishedYear = b.PublishedYear,
            AuthorName = b.Author.FullName,
            Categories = b.Categories.Select(c => c.Name).ToList(),
            IsAvailable = b.IsAvailable
        });
    }

    public async Task<ApiResponse<string>> CreateAsync(CreateBookDto dto)
    {
        var author = await context.Authors.FindAsync(dto.AuthorId);
        if (author == null)
            return ApiResponse<string>.Fail("Author not found");

        var book = new Book
        {
            Title = dto.Title,
            PublishedYear = dto.PublishedYear,
            AuthorId = dto.AuthorId
        };

        await context.Books.AddAsync(book);
        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Created");
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateBookDto dto)
    {
        var book = await context.Books.FindAsync(id);
        if (book == null)
            return ApiResponse<string>.Fail("Not found");

        book.Title = dto.Title;
        book.PublishedYear = dto.PublishedYear;
        book.AuthorId = dto.AuthorId;

        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Updated");
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id)
    {
        var book = await context.Books.FindAsync(id);
        if (book == null)
            return ApiResponse<string>.Fail("Not found");

        context.Books.Remove(book);
        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Deleted");
    }

    //  Assign Categories
    public async Task<ApiResponse<string>> AssignCategories(int bookId, List<int> categoryIds)
    {
        var book = await context.Books
            .Include(x => x.Categories)
            .FirstOrDefaultAsync(x => x.Id == bookId);

        if (book == null)
            return ApiResponse<string>.Fail("Book not found");

        var categories = await context.Categories
            .Where(x => categoryIds.Contains(x.Id))
            .ToListAsync();

        book.Categories = categories;

        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Categories assigned");
    }
}