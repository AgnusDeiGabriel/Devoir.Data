using Microsoft.AspNetCore.Mvc;
using MyApi.Models;
using System.Collections.Generic;
using System.Linq;


namespace book.Controllers
{
    [ApiController]
    [Route("{Book}")]
    public class BookController : ControllerBase
    {
        private static List<Book> books = new List<Book>
        {
            new Book {Id = 1, Title = "Bouki ak Malis", Author = "Agnus Dei Gabriel"},
            new Book {Id = 2, Title = "Peter Pan", Author = "Keno Lee"}
        };
        [HttpGet]
        public ActionResult<List<Book>> GetAll()
        {
            return books;
        }
        [HttpGet("{id}")]
        public ActionResult<Book> GetById(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound("Liv sa pa la!");
            return Ok (book);
        }
        [HttpPost]
        public ActionResult AddBook(BookDto bookDto)
        {
            var book = new Book
            {
                Id = books.Max(b => b.Id) + 1,
                Title = bookDto.Title,
                Author = bookDto.Author,
                Price = bookDto.Price

            };
            books.Add(book);
            return Created("", book);
        }

    }
}