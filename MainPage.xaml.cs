using Pizzeria.Models;
namespace Pizzeria;

    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            LoadMenu();
        }
        private void LoadMenu()
        {
            var pizzas = new List<Pizza>
            {
                new Pizza {Id = 1, Name = "Маргарита", Description = "Томаты, Моцарелла, Базилик", BasePrice = 350},
                new Pizza {Id = 2, Name = "Пепперони", Description = "Острая колбаса, Моцарелла", BasePrice = 450},
                new Pizza {Id = 3, Name = "Четыре сыра", Description = "Пармезан, Дорблю, Моцарелла, Гауда", BasePrice = 500}


            };
            PizzaList.ItemsSource = pizzas;
        }


    private async void OnSelectPizza(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var selectedPizza = (Pizza)button.CommandParameter;


        await Shell.Current.GoToAsync(nameof(ConstructorPage), new Dictionary<string, object>
    {
        { "SelectedPizza", selectedPizza }
    });
    }
    private async void OnGoToCart(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CartPage));
    }
}


