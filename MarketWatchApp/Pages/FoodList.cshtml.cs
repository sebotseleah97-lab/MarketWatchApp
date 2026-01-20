using Microsoft.AspNetCore.Mvc.RazorPages;
using StockMarketTracker.Models; // Must match your project namespace
using System.Collections.Generic;

namespace StockMarketTracker.Pages
{
    public class FoodListModel : PageModel
    {
        public List<Item> Items { get; set; } = new List<Item>();

        public void OnGet()
        {
            Items = new List<Item>
            {
                new Item { Name = "Carrot", Type = "Vegetable" },
                new Item { Name = "Spinach", Type = "Vegetable" },
                new Item { Name = "Broccoli", Type = "Vegetable" },
                new Item { Name = "Bell Pepper", Type = "Vegetable" },
                new Item { Name = "Cabbage", Type = "Vegetable" },

                new Item { Name = "Apple", Type = "Fruit" },
                new Item { Name = "Banana", Type = "Fruit" },
                new Item { Name = "Orange", Type = "Fruit" },
                new Item { Name = "Mango", Type = "Fruit" },
                new Item { Name = "Grapes", Type = "Fruit" }
            };
        }
    }
}
