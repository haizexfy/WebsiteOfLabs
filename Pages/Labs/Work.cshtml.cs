using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebsiteOfLabs.Pages.Labs;

public class WorkModel : PageModel
{
    [FromRoute] public int Id { get; set; }
    public string LabTitle => Id switch
    {
        1 => "Laboratory Work 1 — Input, functions, classes and matrices",
        2 => "Laboratory Work 2 — Container classes",
        3 => "Laboratory Work 3 — Class hierarchy and inheritance",
        4 => "Laboratory Work 4 — ArrayList and BitArray",
        5 => "Laboratory Work 5 — Graphics and COM integration",
        _ => "Laboratory Work"
    };

    public IActionResult OnGet()
    {
        if (Id is < 1 or > 5) return NotFound();
        ViewData["Title"] = LabTitle;
        ViewData["ShowHomeLink"] = true;
        return Page();
    }
}