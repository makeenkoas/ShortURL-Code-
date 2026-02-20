using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace UrlShortener.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    // Главная страница - показывает таблицу
    public async Task<IActionResult> Index()
    {
        var urls = await _context.UrlRecords
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
        return View(urls);
    }

    // Создание короткой ссылки
    [HttpPost]
    public async Task<IActionResult> Create(string longUrl)
    {
        if (string.IsNullOrWhiteSpace(longUrl))
        {
            TempData["Error"] = "Введите ссылку!";
            return RedirectToAction("Index");
        }

        if (!Uri.TryCreate(longUrl, UriKind.Absolute, out _))
        {
            TempData["Error"] = "Это не похоже на ссылку!";
            return RedirectToAction("Index");
        }

        string shortCode;
        bool exists;
        do
        {
            shortCode = ShortCodeGenerator.Generate();
            exists = await _context.UrlRecords.AnyAsync(u => u.ShortCode == shortCode);
        } while (exists);

        var urlRecord = new UrlRecord
        {
            LongUrl = longUrl,
            ShortCode = shortCode,
            CreatedAt = DateTime.Now,
            ClickCount = 0
        };

        _context.UrlRecords.Add(urlRecord);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    // Переход по короткой ссылке
    public async Task<IActionResult> RedirectToLong(string code)
    {
        var url = await _context.UrlRecords
            .FirstOrDefaultAsync(u => u.ShortCode == code);

        if (url == null)
        {
            return NotFound();
        }

        url.ClickCount++;
        await _context.SaveChangesAsync();

        return Redirect(url.LongUrl);
    }

    // Удаление
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var url = await _context.UrlRecords.FindAsync(id);
        if (url != null)
        {
            _context.UrlRecords.Remove(url);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    // Страница редактирования
    public async Task<IActionResult> Edit(int id)
    {
        var url = await _context.UrlRecords.FindAsync(id);
        if (url == null)
        {
            return NotFound();
        }
        return View(url);
    }

    // Сохранение редактирования
    [HttpPost]
    public async Task<IActionResult> Edit(int id, string longUrl)
    {
        var url = await _context.UrlRecords.FindAsync(id);
        if (url == null)
        {
            return NotFound();
        }

        url.LongUrl = longUrl;
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}