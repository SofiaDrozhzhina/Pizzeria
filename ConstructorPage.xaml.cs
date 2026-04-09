using Pizzeria.Models;

namespace Pizzeria;

[QueryProperty(nameof(SelectedPizza), "SelectedPizza")]
public partial class ConstructorPage : ContentPage
{
    private readonly Pizzeria.Services.CartService _cartService;
    private Pizza _selectedPizza;
    public Pizza SelectedPizza
    {
        get => _selectedPizza;
        set
        {
            _selectedPizza = value;
            PizzaNameLabel.Text = _selectedPizza.Name;
        }
    }
    public ConstructorPage(Pizzeria.Services.CartService cartService)
	{
		InitializeComponent();
        _cartService = cartService;
        LoadData();
	}
    private void LoadData()
    {
        var sizes = new List<PizzaSize>
        {
            new PizzaSize { Name = "Маленькая", Multiplier = 1.0m },
            new PizzaSize { Name = "Средняя", Multiplier = 1.3m },
            new PizzaSize { Name = "Большая", Multiplier = 1.6m }
        };
        SizePicker.ItemsSource = sizes;
        SizePicker.ItemDisplayBinding = new Binding("Name");

        IngredientsList.ItemsSource = new List<Ingredient>
        {
            new Ingredient { Name = "Грибы (+50₽)", Price = 50 },
            new Ingredient { Name = "Доп. сыр (+70₽)", Price = 70 },
            new Ingredient { Name = "Ветчина (+80₽)", Price = 80 }
        };
    }

    private async void OnAddToCart(object sender, EventArgs e)
    {
        var selectedSize = (PizzaSize)SizePicker.SelectedItem;
        if (selectedSize == null) { await DisplayAlert("Ошибка", "Выберите размер", "OK"); return; }

        var cartItem = new CartItem
        {
            Pizza = SelectedPizza,
            Size = selectedSize,
            SelectedIngredients = ((List<Ingredient>)IngredientsList.ItemsSource).Where(i => i.IsSelected).ToList()
        };

        _cartService.AddToCart(cartItem); // ДОБАВЛЕНИЕ В ОБЩУЮ КОРЗИНУ
        await DisplayAlert("Успешно", "Пицца добавлена!", "OK");
        await Shell.Current.GoToAsync("..");
    }
}
