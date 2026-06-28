using Application.Models;
using DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers
{
  
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AccountController(SignInManager<User> signInManager, UserManager<User> userManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto register)
        {
            if (ModelState.IsValid)
            {
                var user =new User { UserName=register.Email, Email=register.Email };
                var res =await _userManager.CreateAsync(user,register.Password);
                if (res.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }
               
            }
            return View(register);
        }

        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var res = await _signInManager.PasswordSignInAsync(loginDto.Email, loginDto.Password, loginDto.RememberMe, false);

            if (res.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

         
            ModelState.AddModelError(string.Empty, "ایمیل یا رمز عبور اشتباه است.");

            return View(loginDto);
        }

        public async Task<IActionResult> Logout()
        {

  

            await _signInManager.SignOutAsync();

               return RedirectToAction("Index", "Home");
      

          
        }





    }
}
