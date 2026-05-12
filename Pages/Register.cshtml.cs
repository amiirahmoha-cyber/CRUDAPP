using Microsoft.AspNetCore.Mvc; 
using Microsoft.AspNetCore.Mvc.RazorPages; 
 
public class RegisterModel: PageModel 
{ 
 
    private readonly AppDbContext _context; 
    public RegisterModel(AppDbContext context) 
    { 
        _context=context; 
    } 
 
    [BindProperty]
     public string name { get; set; } 
    [BindProperty] 
    public string email { get; set; } 
    [BindProperty] 
    public int age { get; set; } 
    [BindProperty] 
    public string Department { get; set; } 
  
    public IActionResult OnPost() 
    { 
        var student = new Student
        {
            name=name, 
            email= email, 
            age=age,
            Department=Department, 
        }; 
        _context.students.Add(student); 
        _context.SaveChanges(); 
         
      return RedirectToPage(); 
 
    } 
     
 
} 