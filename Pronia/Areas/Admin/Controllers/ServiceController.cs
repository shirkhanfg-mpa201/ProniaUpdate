using Microsoft.AspNetCore.Mvc;
using Pronia.Contexts;

namespace Pronia.Areas.Admin.Controllers;
[Area("Admin")]

public class ServiceController : Controller
{
    private readonly AppDBContext _context;


    public ServiceController(AppDBContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var shippingItems = _context.Services.ToList();
        return View(shippingItems);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Create(Models.Service service)
    {
        if (!ModelState.IsValid)
        {
            return View(service);
        }
        _context.Services.Add(service);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

   
    public IActionResult Delete(int id)
    {
        var item = _context.Services.Find(id);
        if (item == null)
        {
            return NotFound();
        }
        _context.Services.Remove(item);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
    

    public IActionResult Update(int id)
    {
        var service = _context.Services.Find(id);
        if (service is null)
        {
            return NotFound();
        }
        return View(service);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(Service service)
    {
        if (!ModelState.IsValid)
        {
            return View(service);
        }

        var existService = _context.Services.Find(service.Id);
        if (existService == null)
        {
            return NotFound();
        }

        existService.Title = service.Title;
        existService.Description = service.Description;
        existService.ImageUrl = service.ImageUrl;
        _context.Services.Update(existService);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

}

