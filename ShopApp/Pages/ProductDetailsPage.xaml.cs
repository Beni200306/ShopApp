using ShopApp.ViewModels;
namespace ShopApp.Pages;

public partial class ProductDetailsPage : ContentPage
{
	public ProductDetailsPage(ProductDetailsViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}