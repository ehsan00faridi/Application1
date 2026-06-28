
using BuinassLogic.BookService;
using DataAccess.database;
using DataAccess.Models;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Application.viewComponent
{
    public class Bookcalss:ViewComponent
    {
        private readonly ApplicationDbContext _repository;

        public Bookcalss(ApplicationDbContext repository)
        {
            _repository = repository;
        }

    
        public async Task <IViewComponentResult> InvokeAsync(bool ShowHome, bool IsNew) {

            if (ShowHome)
            {
                var book = await _repository.books.Where(i=>i.ShomeHomePage==ShowHome) .Include(i => i.Author).ToListAsync();
                return View("/Views/Shared/Component/Bookcalss.cshtml", book);
            }
            else
            {

                var book = await _repository.books
                    .Include(i => i.Author).ToListAsync();
                return View("/Views/Shared/Component/Bookcalss.cshtml", book);
            }
            
        }
    }
}
