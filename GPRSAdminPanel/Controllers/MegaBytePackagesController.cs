using GPRSAdminPanel.Constants;
using GPRSAdminPanel.Data;
using GPRSAdminPanel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GPRSAdminPanel.Controllers;

[Authorize(Roles = Roles.Admin)]
public class MegaBytePackagesController : Controller
{
    private readonly ApplicationDbContext _context;

    public MegaBytePackagesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var packages = await _context.MegaBytePackages
            .OrderByDescending(p => p.AddedDate)
            .ToListAsync();
        return View(packages);
    }

    public IActionResult Create()
    {
        return View(new MegaBytePackage { AddedDate = DateTime.Now });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MegaBytePackage model)
    {
        if (!ModelState.IsValid)
            return View(model);

        model.AddedDate = DateTime.Now;
        _context.MegaBytePackages.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Пакет МБ успешно добавлен.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var package = await _context.MegaBytePackages.FindAsync(id);
        if (package == null) return NotFound();

        return View(package);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MegaBytePackage model)
    {
        if (id != model.Id) return NotFound();

        if (!ModelState.IsValid)
            return View(model);

        _context.Update(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Пакет МБ успешно обновлён.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var package = await _context.MegaBytePackages.FindAsync(id);
        if (package == null) return NotFound();

        return View(package);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var package = await _context.MegaBytePackages.FindAsync(id);
        if (package != null)
        {
            _context.MegaBytePackages.Remove(package);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Пакет МБ успешно удалён.";
        }

        return RedirectToAction(nameof(Index));
    }
}
