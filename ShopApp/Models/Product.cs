using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Models
{
    public partial class Product:ObservableObject
    {
        [ObservableProperty]
        [property: PrimaryKey]
        [property: AutoIncrement]
        int id;
        [ObservableProperty]
        string? name;
        [ObservableProperty]
        string? description;
        [ObservableProperty]
        int price;
        [ObservableProperty]
        int quantity;
        [ObservableProperty]
        string? imageFile;

        public override string ToString()
        {
            return $"Name: {this.name} Description: {this.description}" +
                $" Price: {this.price} Quantity: {this.quantity}";
        }
    }
}
