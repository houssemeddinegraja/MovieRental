using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP1_ASP_Core.Models;
using TP1_ASP_Core.Services;

namespace TP1_ASP_Core.Controllers;

public class CustomerController : Controller
{
    private readonly ICustomerService _customers;

    public CustomerController(ICustomerService customers)
    {
        _customers = customers;
    }

    public async Task<IActionResult> Index(string method = "include")
    {
        var result = await _customers.GetIndexAsync(method);
        ViewData["Sql"] = result.Sql;
        ViewData["Method"] = method;
        return View(result.Rows);
    }

    public async Task<IActionResult> Create()
    {
        await LoadMembershipsAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer c)
    {
        if (!ModelState.IsValid)
        {
            await LoadMembershipsAsync();
            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return View(c);
        }

        await _customers.CreateAsync(c);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadMembershipsAsync()
    {
        var memberships = await _customers.GetMembershipsAsync();
        ViewBag.Memberships = memberships
            .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() })
            .ToList();
    }
}