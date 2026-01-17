using AutoMapper;
using LibraryManagement.API.Data;
using LibraryManagement.API.DTOs;
using LibraryManagement.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public BooksController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Books
        // Guest: Chỉ xem sách công khai (IsPublic = true)
        // User đã login: Xem tất cả
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks()
        {
            IQueryable<Book> query = _context.Books.Include(b => b.Category);

            // Nếu chưa đăng nhập → chỉ lấy sách công khai
            if (!User.Identity!.IsAuthenticated)
            {
                query = query.Where(b => b.IsPublic);
            }

            var books = await query.ToListAsync();
            return Ok(_mapper.Map<List<BookDto>>(books));
        }

        // GET: api/Books/5
        // Ai cũng xem được (nhưng Guest chỉ xem được sách công khai)
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<BookDto>> GetBook(int id)
        {
            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
                return NotFound(new { Message = "Không tìm thấy sách!" });

            // Nếu sách không công khai và user chưa đăng nhập → Forbidden
            if (!book.IsPublic && !User.Identity!.IsAuthenticated)
                return Forbid();

            return Ok(_mapper.Map<BookDto>(book));
        }

        // POST: api/Books
        // Admin hoặc Librarian được thêm
        [HttpPost]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<ActionResult<BookDto>> PostBook(BookCreateDto bookDto)
        {
            // Kiểm tra CategoryId có tồn tại không
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == bookDto.CategoryId);
            if (!categoryExists)
                return BadRequest(new { Message = "Thể loại không tồn tại!" });

            var book = _mapper.Map<Book>(bookDto);
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            // Load lại Category để trả về
            await _context.Entry(book).Reference(b => b.Category).LoadAsync();

            var result = _mapper.Map<BookDto>(book);
            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, result);
        }

        // PUT: api/Books/5
        // Admin hoặc Librarian được sửa
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> PutBook(int id, BookCreateDto bookDto)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound(new { Message = "Không tìm thấy sách!" });

            // Kiểm tra CategoryId
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == bookDto.CategoryId);
            if (!categoryExists)
                return BadRequest(new { Message = "Thể loại không tồn tại!" });

            // Cập nhật
            book.Title = bookDto.Title;
            book.Author = bookDto.Author;
            book.ISBN = bookDto.ISBN;
            book.PublishedYear = bookDto.PublishedYear;
            book.Price = bookDto.Price;
            book.CategoryId = bookDto.CategoryId;
            book.IsPublic = bookDto.IsPublic;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Books/5
        // CHỈ Admin được xóa (Librarian KHÔNG được xóa)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound(new { Message = "Không tìm thấy sách!" });

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

