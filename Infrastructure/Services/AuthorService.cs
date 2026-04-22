using Domain.Dtos;
using Domain.Entities;
using Domain.Responses;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class AuthorService(ApplicationDbContext context) : IAuthorService
{
    public async Task<ApiResponse<List<AuthorDto>>> GetAllAuthorsAsync()
    {
        var authors = await context.Authors
            .Select(x => new AuthorDto
            {
                Id = x.Id,
                FullName = x.FullName
            }).ToListAsync();

        return ApiResponse<List<AuthorDto>>.Success(authors);
    }

    public async Task<ApiResponse<AuthorDto>> GetAuthorByIdAsync(int id)
    {
        var author = await context.Authors.FindAsync(id);

        if (author == null)
            return ApiResponse<AuthorDto>.Fail("Not found");

        return ApiResponse<AuthorDto>.Success(new AuthorDto
        {
            Id = author.Id,
            FullName = author.FullName
        });
    }

    public async Task<ApiResponse<string>> CreateAuthorAsync(CreateAuthorDto dto)
    {
        var author = new Author
        {
            FullName = dto.FullName
        };

        await context.Authors.AddAsync(author);
        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Created successfully");
    }

    public async Task<ApiResponse<string>> UpdateAuthorAsync(int id, UpdateAuthorDto dto)
    {
        var author = await context.Authors.FindAsync(id);

        if (author == null)
            return ApiResponse<string>.Fail("Not found");

        author.FullName = dto.FullName;

        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Updated successfully");
    }

    public async Task<ApiResponse<string>> DeleteAuthorAsync(int id)
    {
        var author = await context.Authors.FindAsync(id);

        if (author == null)
            return ApiResponse<string>.Fail("Not found");

        context.Authors.Remove(author);
        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Deleted successfully");
    }
}