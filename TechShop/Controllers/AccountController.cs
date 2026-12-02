using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using TechShop.Data;
using TechShop.Models;
using TechShop.Services;

namespace TechShop.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmailSender _emailSender;

        public AccountController(AppDbContext context, IEmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }


        [HttpGet]
        public IActionResult Register()
        {

            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);


            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Пользователь с такой почтой уже существует.");
                return View(model);
            }


            var user = new User
            {
                Email = model.Email,

                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                CreatedAt = DateTime.UtcNow,
                EmailConfirmed = false,

                EmailConfirmationToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();


            var confirmationLink = Url.Action("ConfirmEmail", "Account",
                new { userId = user.Id, token = user.EmailConfirmationToken }, Request.Scheme);


            await _emailSender.SendEmailAsync(user.Email, "Подтверждение регистрации в TechShop",
                $"Пожалуйста, подтвердите ваш аккаунт, перейдя по ссылке: <a href='{confirmationLink}'>Подтвердить почту</a>");

            return View("RegisterConfirmation");
        }


        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(int userId, string token)
        {
            var user = await _context.Users.FindAsync(userId);


            if (user == null || user.EmailConfirmationToken != token)
            {
                return BadRequest("Неверная или устаревшая ссылка для подтверждения.");
            }

            user.EmailConfirmed = true;
            user.EmailConfirmationToken = null; 
            await _context.SaveChangesAsync();

            return View("ConfirmEmailSuccess");
        }


        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);


            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Неверный email или пароль.");
                return View(model);
            }


            if (!user.EmailConfirmed)
            {
                ModelState.AddModelError("", "Вы должны подтвердить свою почту перед входом.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);


            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }


        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user == null) return View("ForgotPasswordConfirmation");


            user.PasswordResetToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            user.ResetTokenExpires = DateTime.UtcNow.AddHours(1);
            await _context.SaveChangesAsync();

            var resetLink = Url.Action("ResetPassword", "Account",
                new { email = user.Email, token = user.PasswordResetToken }, Request.Scheme);

            await _emailSender.SendEmailAsync(user.Email, "Сброс пароля в TechShop",
                $"Для сброса пароля перейдите по ссылке: <a href='{resetLink}'>Сбросить пароль</a>");

            return View("ForgotPasswordConfirmation");
        }

        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            if (email == null || token == null) return BadRequest("Неверная ссылка.");
            return View(new ResetPasswordViewModel { Email = email, Token = token });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);


            if (user == null || user.PasswordResetToken != model.Token || user.ResetTokenExpires < DateTime.UtcNow)
            {
                ModelState.AddModelError("", "Неверный или просроченный токен сброса пароля.");
                return View(model);
            }


            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            user.PasswordResetToken = null;
            user.ResetTokenExpires = null;
            await _context.SaveChangesAsync();

            return View("ResetPasswordSuccess");
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return RedirectToAction("Login");

            var user = await _context.Users.FindAsync(int.Parse(userId));
            if (user == null) return NotFound();

            ViewBag.OrderCount = await _context.Orders.CountAsync(o => o.UserId == user.Id);

            return View(user);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Settings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.Users.FindAsync(int.Parse(userId));
            if (user == null) return NotFound();

            var model = new UpdateProfileViewModel
            {
                FullName = user.FullName ?? "",
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                Email = user.Email
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(UpdateProfileViewModel model)
        {
            if (!ModelState.IsValid) return View("Settings", model);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.Users.FindAsync(int.Parse(userId));

            if (user == null) return NotFound();


            if (user.Email != model.Email)
            {
                var emailExists = await _context.Users.AnyAsync(u => u.Email == model.Email && u.Id != user.Id);
                if (emailExists)
                {
                    ModelState.AddModelError("Email", "Этот Email уже занят другим пользователем.");
                    return View("Settings", model);
                }
                user.Email = model.Email;
            }

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Настройки успешно сохранены!";

            return RedirectToAction(nameof(Profile));
        }
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var uid = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var usr = await _context.Users.FindAsync(int.Parse(uid));
                ViewBag.OrderCount = await _context.Orders.CountAsync(o => o.UserId == usr.Id);
                return View("Profile", usr);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.Users.FindAsync(int.Parse(userId));

            if (user == null) return NotFound();

            if (!BCrypt.Net.BCrypt.Verify(model.CurrentPassword, user.PasswordHash))
            {
                ModelState.AddModelError("CurrentPassword", "Текущий пароль введен неверно.");
                ViewBag.OrderCount = await _context.Orders.CountAsync(o => o.UserId == user.Id);
                return View("Profile", user);
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Пароль успешно изменен!";
            return RedirectToAction(nameof(Profile));
        }
    }
}