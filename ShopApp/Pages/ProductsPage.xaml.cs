using CommunityToolkit.Mvvm.Messaging;
using ShopApp.ViewModels;

namespace ShopApp.Pages;

public partial class ProductsPage : ContentPage
{
    ProductsViewModel vm;
    public ProductsPage(ProductsViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
        this.vm = vm;
        WeakReferenceMessenger.Default.Register<string>(this, async (r, m) =>
        {
            await DisplayAlert("Figyelmeztetés", m, "OK");
        });
    }

    public async void OnLoad(object sender, EventArgs e)
    {
        await vm.InitAsync();
    }
}