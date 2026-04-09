using Pizzeria.Models;
namespace Pizzeria;

public partial class CartPage : ContentPage
{
    private readonly Pizzeria.Services.CartService _cartService;
    public CartPage(Pizzeria.Services.CartService cartService)
	{
		InitializeComponent();
        _cartService = cartService;

        CartList.ItemsSource = _cartService.Items;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        TotalLabel.Text = $"Итого: {_cartService.TotalAmount:F0} ₽";
    }

    private void OnRemoveClicked(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        var item = (CartItem)btn.CommandParameter;
        _cartService.RemoveFromCart(item);
        TotalLabel.Text = $"Итого: {_cartService.TotalAmount:F0} ₽";
    }

    private void OnCheckoutClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync(nameof(CheckoutPage));
    }
}
