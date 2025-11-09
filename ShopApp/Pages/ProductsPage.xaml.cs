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
	}

    public async void OnLoad(object sender, EventArgs e)
    {
        await vm.InitAsync();
    }
}