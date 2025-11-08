using ShopApp.ViewModels;

namespace ShopApp.Pages;

public partial class ProductsPage : ContentPage
{
	public ProductsPage(ProductsViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}