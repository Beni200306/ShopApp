using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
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
            if (EditedProduct.Name is null
                || EditedProduct.Description is null
                || EditedProduct.Price==0
                || EditedProduct.Quantity==0)
            {
                WeakReferenceMessenger.Default.Send("Töltse ki az összes mezőt");
                return;
            }


            if (EditedProduct is not null)
            {
                if (EditedProduct.Id==0)
                {
                    db.CreateProductAsync(EditedProduct);
                }
                else
                {
                    db.UpdateProductAsync(EditedProduct);
                }
            }
            EditedProduct = new Product();
        }
        [RelayCommand]
        public void Cancel()
        {
            EditedProduct = new Product();
            Shell.Current.GoToAsync("//TabBar/MainPage/Productpage");
        }
        [RelayCommand]
        public async void PickPhoto()
        {
            var photo = await MediaPicker.Default.PickPhotoAsync();

            if (photo is not null)
            {
                var path=Path.Combine(FileSystem.Current.AppDataDirectory, EditedProduct.Name+"_"+photo.FileName);

                if (!File.Exists(path))
                {
                    using Stream stream =await photo.OpenReadAsync();
                    using FileStream fs = File.OpenWrite(path);
                    await stream.CopyToAsync(fs);
                }
                EditedProduct.ImageFile = path;
            
            }
        }
        [RelayCommand]
        public async void TakePhoto()
        {
            if (!MediaPicker.Default.IsCaptureSupported)
            {
                return;
            }
            
            var photo = await MediaPicker.Default.CapturePhotoAsync();

            if (photo is not null)
            {
                var path = Path.Combine(FileSystem.Current.AppDataDirectory, EditedProduct.Name + "_" + photo.FileName);

                if (!File.Exists(path))
                {
                    using Stream stream = await photo.OpenReadAsync();
                    using FileStream fs = File.OpenWrite(path);
                    await stream.CopyToAsync(fs);
                }
                EditedProduct.ImageFile = path;

            }
        }

    }
}
