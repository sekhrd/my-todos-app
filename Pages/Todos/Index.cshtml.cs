using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyFirstApp.Data;
using MyFirstApp.Models;

namespace MyFirstApp.Pages.Todos;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    [BindProperty]
    public string Title { get; set; } = string.Empty;

    public List<Todo> Todos { get; set; } = new();

    public async Task OnGetAsync()
    {
        Todos = await _db.Todos.OrderBy(t => t.CreatedAt).ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!string.IsNullOrWhiteSpace(Title))
        {
            _db.Todos.Add(new Todo { Title = Title.Trim() });
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleAsync(int id)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo != null)
        {
            todo.IsDone = !todo.IsDone;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo != null)
        {
            _db.Todos.Remove(todo);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}