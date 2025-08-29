using Microsoft.AspNetCore.Mvc;
using ProductInventoryManager.Models;
using ProductInventoryManager.Services;

namespace ProductInventoryManager.Controllers;

public class ProductsController(IInventoryService inventory) : Controller
{
    private readonly IInventoryService _inventory = inventory;

    // GET: /Products
    public IActionResult Index(string? q = null)
    {
        var items = string.IsNullOrWhiteSpace(q) ? _inventory.GetAll() : _inventory.Search(q).ToList();
        ViewBag.Query = q ?? "";
        ViewBag.Count = _inventory.Count();
        ViewBag.TotalValue = _inventory.TotalValue();
        return View(items);
    }

    // GET: /Products/Details/5
    public IActionResult Details(int id)
    {
        var p = _inventory.GetById(id);
        if (p == null) return NotFound();
        return View(p);
    }

    // GET: /Products/Create
    public IActionResult Create() => View(new Product());

    // POST: /Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid) return View(product);
        try
        {
            _inventory.Add(product);
            TempData["Toast"] = "Product added";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(product);
        }
    }

    // GET: /Products/Edit/5
    public IActionResult Edit(int id)
    {
        var p = _inventory.GetById(id);
        if (p == null) return NotFound();
        return View(p);
    }

    // POST: /Products/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Product product)
    {
        if (!ModelState.IsValid) return View(product);
        try
        {
            _inventory.Update(product);
            TempData["Toast"] = "Product updated";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(product);
        }
    }

    // GET: /Products/Delete/5
    public IActionResult Delete(int id)
    {
        var p = _inventory.GetById(id);
        if (p == null) return NotFound();
        return View(p);
    }

    // POST: /Products/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        _inventory.Remove(id);
        TempData["Toast"] = "Product deleted";
        return RedirectToAction(nameof(Index));
    }
}
