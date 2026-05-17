using di_app.Models;
using di_app.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace di_app.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }
        [HttpGet]
        public JsonResult GetAll()
        {
            var books = _bookService.GetBooks();
            return Json(books);
        }
        [HttpGet("{id}")]
        public JsonResult Get(int id)
            => Json(_bookService.GetBookById(id));

        [HttpPost]
        public JsonResult Add([FromBody] Book book)
        {
            var result = _bookService.AddBook(book);
            if (result != null)
            {
                return Json(result);

            }
            else
            {
                return Json(new { Message = "Book with the same title already exists." });
            }
        }
        [HttpPut("{id}")]
        public IActionResult Edit(int id, [FromBody] Book book)
        {
            var result = _bookService.EditBook(id, book);
            if (result != null)
            {
                return Ok(result);

            }
            else
            {
                return BadRequest(result);
            }
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _bookService.DeleteBook(id);
            if (result != null)
            {
                return Ok(result);

            }
            else
            {
                return BadRequest(result);
            }
        }
        /**
         *Сделать модель Student и книга one to many
         *добавить сервис для студента
         *Зарегистрировать сервис в DI (Program.cs)
         *Создать контроллер для студента и реализовать CRUD операции
         *
         *
         */
    }
}
