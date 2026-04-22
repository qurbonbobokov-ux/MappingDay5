using Domain.Dtos;
using Domain.Entities;
using Domain.Responses;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class MemberService(ApplicationDbContext context) : IMemberService
{
    public async Task<ApiResponse<List<MemberDto>>> GetAllAsync()
    {
        var data = await context.Members
            .Select(x => new MemberDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email
            }).ToListAsync();

        return ApiResponse<List<MemberDto>>.Success(data);
    }

    public async Task<ApiResponse<MemberDto>> GetByIdAsync(int id)
    {
        var m = await context.Members.FindAsync(id);

        if (m == null)
            return ApiResponse<MemberDto>.Fail("Not found");

        return ApiResponse<MemberDto>.Success(new MemberDto
        {
            Id = m.Id,
            FullName = m.FullName,
            Email = m.Email
        });
    }

    public async Task<ApiResponse<string>> CreateAsync(CreateMemberDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
            return ApiResponse<string>.Fail("FullName is required");

        if (string.IsNullOrWhiteSpace(dto.Email))
            return ApiResponse<string>.Fail("Email is required");

        var exists = await context.Members
            .AnyAsync(x => x.Email == dto.Email);

        if (exists)
            return ApiResponse<string>.Fail("Email already exists");

        var m = new Member
        {
            FullName = dto.FullName,
            Email = dto.Email
        };

        await context.Members.AddAsync(m);
        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Created");
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateMemberDto dto)
    {
        var m = await context.Members.FindAsync(id);

        if (m == null)
            return ApiResponse<string>.Fail("Not found");

        var emailExists = await context.Members
            .AnyAsync(x => x.Email == dto.Email && x.Id != id);

        if (emailExists)
            return ApiResponse<string>.Fail("Email already in use");

        m.FullName = dto.FullName;
        m.Email = dto.Email;

        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Updated");
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id)
    {
        var m = await context.Members.FindAsync(id);

        if (m == null)
            return ApiResponse<string>.Fail("Not found");

        context.Members.Remove(m);
        await context.SaveChangesAsync();

        return ApiResponse<string>.Success("Deleted");
    }
}