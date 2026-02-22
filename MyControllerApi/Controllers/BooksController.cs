using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyControllerApi.Data;
using MyControllerApi.Models;

namespace MyControllerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{   
    private readonly MyControllerApiContext _context;

    public BooksController(MyControllerApiContext context)
    {
        _context = context;
    }

    private async Task<Book?> GetBookById(int id)
    {
        return await _context.Books.FindAsync(id);
    }

    [HttpGet]
    public async Task<ActionResult<List<Book>>> List()
    {
        return Ok(await _context.Books.ToListAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<List<Book>>> Retrieve(int id)
    {
        var book = await GetBookById(id);
        if (book == null) return NotFound();
        return Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<Book>> Create(Book newBook)
    {   
        if (newBook == null) return BadRequest();
        _context.Books.Add(newBook);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Retrieve), new { id=newBook.Id }, newBook);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Book updatedBook)
    {    
        var book = await GetBookById(id);
        if (book == null) return NotFound();
        
        book.Title = updatedBook.Title;
        book.Author = updatedBook.Author;
        book.YearPublished = updatedBook.YearPublished;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Patch(int id, UpdateBookDto updatedBook)
    {    
        var book = await GetBookById(id);
        if (book == null) return NotFound();

        if (updatedBook.Title != null) book.Title = updatedBook.Title;
        if (updatedBook.Author != null) book.Author = updatedBook.Author;
        book.YearPublished = updatedBook.YearPublished ?? book.YearPublished;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await GetBookById(id);
        if (book == null) return NotFound();

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        
        return NoContent();
    }
}
