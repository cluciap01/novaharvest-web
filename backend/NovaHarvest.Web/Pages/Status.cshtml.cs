using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class StatusModel : PageModel
{
    public DateTime FechaHora { get; set; }
    public string Servidor { get; set; } = "";
    public int Visitas { get; set; }

    public void OnGet()
    {
        FechaHora = DateTime.Now;
        Servidor = Environment.MachineName;

        SiteStats.Visits++;
        Visitas = SiteStats.Visits;
    }
}
