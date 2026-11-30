using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

[ResponseCache(NoStore = true)]
public class SurplusModel : PageModel
{
    private const decimal SurplusDiscount = 0.30m;
    private const int BoxKg = 5;
    private const int ShelfLifeDays = 7;
    private const int LowStockKg = 50;

    public Surplus Surplus { get; } = new()
    {
        Product = "Cereza Picota",
        Producer = "Huerta Los Castaños",
        Village = "Cabezuela del Valle",
        HarvestDate = DateTime.Today.AddDays(-2),
        AvailableKg = 343,
        ReservedKg = 120,
        PricePerKg = 3.20m,
        Note = "<b>Recoger antes de las 14:00</b>"
    };

    public int AvailableKg { get; private set; }
    public int Boxes { get; private set; }
    public int LooseKg { get; private set; }
    public decimal DiscountedPrice { get; private set; }
    public decimal SurplusValue { get; private set; }
    public DateTime ConsumeBefore { get; private set; }
    public int DaysToConsume { get; private set; }
    public string Status { get; private set; } = "";
    public bool IsUrgent { get; private set; }
    public bool IsSoldOut { get; private set; }

    public void OnGet()
    {
        AvailableKg = Surplus.AvailableKg - Surplus.ReservedKg;

        Boxes = AvailableKg / BoxKg;
        LooseKg = AvailableKg % BoxKg;

        DiscountedPrice = Surplus.PricePerKg * (1 - SurplusDiscount);
        SurplusValue = AvailableKg * DiscountedPrice;

        ConsumeBefore = Surplus.HarvestDate.AddDays(ShelfLifeDays);
        DaysToConsume = (ConsumeBefore - DateTime.Today).Days;

        IsSoldOut = AvailableKg == 0;
        IsUrgent = DaysToConsume <= 2 && AvailableKg > 0;

        if (IsSoldOut)
        {
            Status = "Agotado";
        }
        else if (AvailableKg < LowStockKg)
        {
            Status = "¡Últimos kilos!";
        }
        else
        {
            Status = "Disponible";
        }
    }
}