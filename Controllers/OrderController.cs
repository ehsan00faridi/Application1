using Application.Models;
using BookShop.Models;
using BuinassLogic.OrderService;
using BuinassLogic.OrderService;
using DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookShop.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly OrderService _orderService;
        public OrderController(OrderService orderService) 
        {
              _orderService = orderService;
        }               
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> AddToBasket( [FromBody] AddBasketDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userId == null) 
            {
                return Ok(new {res = false , msg = "شما لاگین نکرده اید"});
            }

            var result = await _orderService.AddToBasket( model.qty, model.bookId,
                Convert.ToInt32(userId));
            return Ok(new {res = true});
        }

       // [Authorize]
        public async Task<IActionResult> Basket()
        {
            int userid = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var data = await _orderService.GetBasketItems(userid);
            return View(data);
        }


        [HttpPost]
        public async Task<IActionResult> RemoveBasket([FromBody] Removebasket removebasket)
        {
            await _orderService.DeleteBasket(removebasket.Id);
            return Ok(new {res = true});
        }

        public async Task <IActionResult> Pay( string address,string mobile)
        {
            int userid = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            await _orderService.Pay(mobile,address,userid);
            return View();
        }

    }
}
