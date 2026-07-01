using System.Security.Claims;
using GuestHouseBookings.BLL.Interfaces;
using GuestHouseBookings.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GuestHouseBookings.DAL.Entities;
namespace GuestHouseBookings.Controllers;

public class AccountController : Controller
{
    private readonly IUserService _userService;

    public AccountController(
        IUserService userService)
    {
        _userService = userService;
    }
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login()
    {
        if(User.Identity?.IsAuthenticated ?? false)
        {
            return RedirectToAction(
                "Index",
                "Home");
        }

        return View();
    }
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }
    [AllowAnonymous]

    [HttpPost]
    public IActionResult Register(
        RegisterViewModel model)
    {
        var user = new GuestHouseBookings.DAL.Entities.User        {
            EmployeeId = model.EmployeeId,
            Name = model.Name,
            Email = model.Email,
            Password = model.Password,
            Role = "Employee"
        };

        _userService.Register(user);

        return RedirectToAction("Login");
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(
        LoginViewModel model)
    {
        var user =
            _userService.Login(
                model.Email,
                model.Password);

        if (user == null)
        {
            ViewBag.Error =
                "Invalid Email or Password";

            return View();
        }

        var claims = new List<Claim>
        {
            
            new Claim(
                ClaimTypes.Name,
                user.Name),

            new Claim(
                ClaimTypes.Role,
                user.Role),

            new Claim(
                "UserId",
                user.UserId.ToString())
        };

        var identity =
            new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

        var principal =
            new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return RedirectToAction(
            "Index",
            "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction(
            "Login");
    }
}