using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopApp.Data;
using ShopApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.ViewModels
{
    [QueryProperty(nameof(EditedProduct), "Product")]
    public partial class ProductEditViewModel:ObservableObject
    {
        IProductsDatabase db;


        [ObservableProperty]
        Product editedProduct;

        public ProductEditViewModel(IProductsDatabase db)
        {
            this.db = db;
            EditedProduct = new Product();
        }

        [RelayCommand]
        public void Add()
        {
            if (EditedProduct is not null)
            {
                if (EditedProduct.Id==0)
                {
                    db.CreateProductAsync(editedProduct);
                }
                else
                {
                    db.UpdateProductAsync(editedProduct);
                }
            }
            EditedProduct = new Product();
        }
        [RelayCommand]
        public void Cancel()
        {
            EditedProduct = new Product();
        }

    }
}
