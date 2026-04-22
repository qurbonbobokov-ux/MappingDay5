using Domain.Dtos;
using Domain.Entities;
using Domain.Responses;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class CategoryService(ApplicationDbContext context) : ICategoryService
{
    public async Task<ApiResponse<List<CategoryDto>>> GetAllAsync()
    {
        var data = await context.Categories
            .Select(x => new CategoryDto
            {
                Id = x.Id,
                Name = x.Name
            }).ToListAsync();

        return ApiResponse<List<CategoryDto>>.Success(data);
    }

    public async Task<ApiResponse<CategoryDto>> GetByIdAsync(int id)
    {
        var c = await context.Categories.FindAsync(id);

        if (c == null)
            return ApiResponse<CategoryDto>.Fail("Not found");

        return ApiResponse<CategoryDto>.Success(new CategoryDto
        {
            Id = c.Id,
            Name = c.Name
        });
    }

    public async Task<ApiResponse<string>> CreateAsync(CreateCategoryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return ApiResponse<string>.Fail("Name is required");

        var exists = await context.Categories
            .AnyAsync(x => x.Name == dto.Name);

        if (exists)
            return ApiResponse<string>.Fail("Category already exists");

        var c = new Category
        {
            Name = dto.Name
        };

        await context.Categories.AddAsync(c);
        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Created");
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var c = await context.Categories.FindAsync(id);

        if (c == null)
            return ApiResponse<string>.Fail("Not found");

        c.Name = dto.Name;

        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Updated");
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id)
    {
        var c = await context.Categories.FindAsync(id);

        if (c == null)
            return ApiResponse<string>.Fail("Not found");

        context.Categories.Remove(c);
        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Deleted");
    }
}