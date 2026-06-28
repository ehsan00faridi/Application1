using BuinassLogic.BookService;
using DataAccess.Models;
using DataAccess.Repositories;
using DataAccess.Repositories.BookRepo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Application.Controllers
{
    public class BookController : Controller
    {
        private readonly BookService _bookService;
        private readonly IRepository<Book> _repository;
        public BookController(BookService bookService, IRepository<Book> repository)
        {
            _bookService = bookService;
            _repository = repository;
        }

        public async Task<IActionResult> Index(int id)
        {      
            Expression<Func<Book, bool>> priceFilter = book => book.Price > 100000;

      
            var expensiveBooksQuery = _repository.GetAllQuery(priceFilter).Include(i=>i.Author);

            List<Book> expensiveBooks = await expensiveBooksQuery.ToListAsync();






            var book = await _bookService.GetBookById(id);
            return View(book);
        }



        public async Task<IActionResult> BookList(int page = 1, int pageSize = 4, string search = null)
        {
            var data = await _bookService.GetBooKPagination(page, pageSize, search);
            ViewBag.search = search;
            return View(data);
        }
        
        
        //  [Authorize]
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var books = await _bookService.GetBooksWithAuthors(a => a.Id == id);
            var book = books.FirstOrDefault();
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

    }
    

}
