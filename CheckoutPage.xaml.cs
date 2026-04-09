using Pizzeria.Services;
namespace Pizzeria;

public partial class CheckoutPage : ContentPage
{
    public CheckoutPage()
    {
        InitializeComponent();
    }
    private async void OnSendOrder(object sender, EventArgs e)
    {
        var cartService = Handler.MauiContext.Services.GetService<CartService>();

        // Логика заказа
        string orderNumber = new Random().Next(1000, 9999).ToString();
        await DisplayAlert("Заказ оформлен!", $"Номер: {orderNumber}\nСумма: {cartService.TotalAmount}₽", "ОК");

        cartService.ClearCart();
        await Shell.Current.GoToAsync("//MainPage");
    }
}