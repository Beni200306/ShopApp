using CommunityToolkit.Mvvm.ComponentModel;
using ShopApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.ViewModels
{
    public partial class ProductDetailsViewModel:ObservableObject
    {
        [ObservableProperty]
        Product product;
    }
}
