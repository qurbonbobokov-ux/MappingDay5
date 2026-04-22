using Domain.Dtos;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorController : ControllerBase
{
    private readonly IAuthorService _service;

    public AuthorController(IAuthorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAuthorsAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
        => Ok(await _service.GetAuthorByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create(CreateAuthorDto dto)
        => Ok(await _service.CreateAuthorAsync(dto));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateAuthorDto dto)
        => Ok(await _service.UpdateAuthorAsync(id, dto));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => Ok(await _service.DeleteAuthorAsync(id));
}