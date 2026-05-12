using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;
    public DeleteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Student User { get; set; }

    public void OnGet(int id)
    {
        User = _context.students.Find(id);
    }

    public IActionResult OnPost()
    {


        _context.students.Remove(User);
        _context.SaveChanges();
        // Redirect to Page
        return RedirectToPage("Students");
    }

}