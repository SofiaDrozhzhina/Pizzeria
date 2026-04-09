using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pizzeria.Models;
using System.Collections.ObjectModel;

namespace Pizzeria.Services;

public class CartService
{
    public ObservableCollection<CartItem> Items { get; } = new();

    public void AddToCart(CartItem item) => Items.Add(item);
    public void RemoveFromCart(CartItem item) => Items.Remove(item);
    public void ClearCart() => Items.Clear();
    public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
}
