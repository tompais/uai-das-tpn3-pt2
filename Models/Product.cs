using System;
using System.Globalization;

namespace UaiDasTpn3Pt2.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Propiedades calculadas para display
    public string PriceFormatted => Price.ToString("C", new CultureInfo("es-AR"));
    public string StockStatus => Stock > 0 ? $"{Stock} en stock" : "Sin stock";
    public bool IsLowStock => Stock > 0 && Stock <= 5;
    public bool IsOutOfStock => Stock == 0;

    // Propiedad para mostrar el nombre de la categoría (se llenará desde el ViewModel o Repository)
    public string CategoryName { get; set; } = string.Empty;
}
