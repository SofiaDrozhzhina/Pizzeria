using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Pizzeria.Models
{
    public class Pizza {
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal BasePrice { get; set; }
    public string ImageUrl { get; set; }
}

public class PizzaSize {
    public string Name { get; set; }
    public decimal Multiplier { get; set; }
}

public class Ingredient : ObservableObject {
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    
    private bool _isSelected;
    public bool IsSelected { get => _isSelected; set => SetProperty(ref _isSelected, value); }
}

    public class CartItem : ObservableObject
    {
        public Pizza Pizza { get; set; }
        public PizzaSize Size { get; set; }
        public List<Ingredient> SelectedIngredients { get; set; } = new();

        private int _quantity = 1;
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (SetProperty(ref _quantity, value))
                    OnPropertyChanged(nameof(TotalPrice)); 
            }
        }

        public decimal TotalPrice => (Pizza.BasePrice * Size.Multiplier + SelectedIngredients.Sum(i => i.Price)) * Quantity;
        public string IngredientsSummary => SelectedIngredients.Any()
            ? string.Join(", ", SelectedIngredients.Select(i => i.Name))
            : "Без добавок";
    }
    public class Order
    {
        public int Id { get; set; }
        public List<CartItem> Items { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string DeliveryAddress { get; set; }

    }
}
