using CommunityToolkit.Mvvm.Messaging;
using ShopApp.ViewModels;

namespace ShopApp.Pages;

public partial class ProductEditPage : ContentPage
{
	public ProductEditPage(ProductEditViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
        //WeakReferenceMessenger.Default.Register<string>(this, async (r, m) =>
        //{
        //    await DisplayAlert("Figyelmeztetés", m, "OK");
        //});
    }
}