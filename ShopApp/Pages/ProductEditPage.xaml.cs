using ShopApp.ViewModels;

namespace ShopApp.Pages;

public partial class ProductEditPage : ContentPage
{
	public ProductEditPage(ProductEditViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}