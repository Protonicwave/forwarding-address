using Aldermouth.Web.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Aldermouth.Web.Pages;

/// <summary>The home page, where people search or choose a subject.</summary>
public class IndexModel(CatalogueContext catalogue) : PageModel
{
    public List<Subject> Subjects { get; private set; } = [];

    public async Task OnGetAsync() =>
        Subjects = await catalogue.Subjects.OrderBy(subject => subject.Number).ToListAsync();
}
