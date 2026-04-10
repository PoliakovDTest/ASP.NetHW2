using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using hw2.Models;

namespace hw2.Controllers;

public class HomeController : Controller
{
    [Route("/")]
    public IActionResult Index()
    {
        ViewBag.Message = "Добро пожаловать в наше первое MVC-приложение!";
        return View();
    }
    [Route("/about")]
    public IActionResult About()
    {
        ViewBag.Info = "Это приложение создано для изучения основ ASP.NET Core MVC.";
        return View();
    }
}