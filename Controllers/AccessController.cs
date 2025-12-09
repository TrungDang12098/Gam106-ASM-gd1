using Microsoft.AspNetCore.Mvc;
using AssignmentGD1.Data;
using AssignmentGD1.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace AssignmentGD1.Controllers
{
    public class AccessController : Controller
    {
        private readonly MinecraftDbContext _context;

        public AccessController(MinecraftDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Account user)
        {
            // SỬA 1: Đổi .Password thành .PasswordHash
            var myUser = _context.Accounts.FirstOrDefault(x => x.Username == user.Username && x.PasswordHash == user.PasswordHash);

            if (myUser != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, myUser.Username),
                    // SỬA 2: Đổi .AccountID thành .PlayerID
                    new Claim("Id", myUser.PlayerID.ToString())
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

                // Chuyển hướng người dùng sang trang Index của AdminController
                return RedirectToAction("Index", "Admin");
            }

            ViewBag.Error = "Sai tài khoản hoặc mật khẩu rồi!";
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Account user)
        {
            if (ModelState.IsValid)
            {
                var check = _context.Accounts.FirstOrDefault(x => x.Username == user.Username);
                if (check == null)
                {
                    user.EXP = 1000;
                    _context.Accounts.Add(user);
                    _context.SaveChanges();
                    return RedirectToAction("Login");
                }
                else
                {
                    ViewBag.Error = "Tên này có người dùng rồi bạn ơi!";
                    return View();
                }
            }
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}