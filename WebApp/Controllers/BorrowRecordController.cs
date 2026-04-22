using Domain.Dtos;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Route("api/borrowrecords")]
public class BorrowController : ControllerBase
{
    private readonly IBorrowService _service;

    public BorrowController(IBorrowService service)
    {
        _service = service;
    }

    // Borrow book
    [HttpPost("borrow")]
    public async Task<IActionResult> Borrow(BorrowDto dto)
        => Ok(await _service.BorrowAsync(dto));

    // Return book
    [HttpPost("return")]
    public async Task<IActionResult> Return(ReturnDto dto)
        => Ok(await _service.ReturnAsync(dto));

    // Current borrowed books
    [HttpGet("borrowed")]
    public async Task<IActionResult> GetBorrowed()
        => Ok(await _service.GetBorrowedAsync());

    // Overdue books (14 days)
    [HttpGet("overdue")]
    public async Task<IActionResult> GetOverdue()
        => Ok(await _service.GetOverdueAsync());
}