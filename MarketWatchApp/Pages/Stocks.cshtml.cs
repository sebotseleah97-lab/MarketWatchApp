using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace MarketWatchApp.Pages
{
    public class StockModel : PageModel
    {
        public List<StockItem> Vegetables { get; set; }
        public List<StockItem> Fruits { get; set; }

        public void OnGet()
        {
            Vegetables = new List<StockItem>
            {
                new StockItem { Name = "Carrot", Price = 12 },
                new StockItem { Name = "Cabbage", Price = 10 },
                new StockItem { Name = "Spinach", Price = 8 },
                new StockItem { Name = "Onion", Price = 9 },
                new StockItem { Name = "Tomato", Price = 11 }
            };

            Fruits = new List<StockItem>
            {
                new StockItem { Name = "Apple", Price = 15 },
                new StockItem { Name = "Banana", Price = 7 },
                new StockItem { Name = "Orange", Price = 10 },
                new StockItem { Name = "Grapes", Price = 18 },
                new StockItem { Name = "Mango", Price = 20 }
            };
        }
    }

    public class StockItem
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
