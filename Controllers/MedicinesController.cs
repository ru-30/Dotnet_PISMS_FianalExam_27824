using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PISMS_Project.Models;
using PISMS_Project.Services;
using PISMS_Project.ViewModels;

namespace PISMS_Project.Controllers;

[Authorize(Roles = "PHARMACIST,ADMINISTRATOR")]
public class MedicinesController(MedicineService service) : Controller
{
    public async Task<IActionResult> Index(string? search, string? category) { ViewBag.Search = search; ViewBag.Category = category; return View(await service.SearchAsync(search, category)); }
    public IActionResult Create() => View(new MedicineFormViewModel());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MedicineFormViewModel model) { if (!ModelState.IsValid) return View(model); var result = await service.CreateAsync(model); if (!result.Success) { ModelState.AddModelError(string.Empty, result.Error!); return View(model); } TempData["Success"] = "Medicine created successfully."; return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Details(string id) { var item = await service.GetAsync(id); return item is null ? NotFound() : View(item); }
    public async Task<IActionResult> Edit(string id) { var item = await service.GetAsync(id); return item is null ? NotFound() : View(new MedicineFormViewModel { MedicineCode = item.MedicineCode, Name = item.Name, Category = item.Category, UnitPrice = item.UnitPrice, QuantityInStock = item.QuantityInStock, ReorderLevel = item.ReorderLevel, ExpiryDate = item.ExpiryDate, PrescriptionOnly = item.PrescriptionOnly }); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, MedicineFormViewModel model) { if (!ModelState.IsValid) return View(model); var result = await service.UpdateAsync(id, model); if (!result.Success) { ModelState.AddModelError(string.Empty, result.Error!); return View(model); } TempData["Success"] = "Medicine updated."; return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id) { var result = await service.DeleteAsync(id); TempData[result.Success ? "Success" : "Error"] = result.Success ? "Medicine removed." : result.Error; return RedirectToAction(nameof(Index)); }
}
