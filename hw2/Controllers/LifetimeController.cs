using hw2.Services;
using Microsoft.AspNetCore.Mvc;

namespace hw2.Controllers;


public class LifetimeController : Controller
{
    private readonly ITransientService _transient;
    private readonly IScopedService _scoped;
    private readonly ISingletonService _singleton;

    public LifetimeController(
        ITransientService transient, 
        IScopedService scoped, 
        ISingletonService singleton)
    {
        _transient = transient;
        _scoped = scoped;
        _singleton = singleton;
    }
    [Route("/lifetime")]
    [HttpGet]
    public IActionResult Index()
    {
        ViewBag.Transient = _transient.Id;
        ViewBag.Scoped = _scoped.Id;
        ViewBag.Singleton = _singleton.Id;
        return View();
    }
}