using ShopApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Data
{
    public class ProductService
    {
        public ProductService()
        {
            this.products = new List<Product>();
            this.products.Add(new Product() { Name = "asd", Price=1500 });
            this.products.Add(new Product() { Name = "asddd", Price=15000 });            
        }
        public event Action<Product> ItemAdded;

        public List<Product> products { get; set; }

        public void Add(Product p)
        {
            products.Add(p);
            ItemAdded?.Invoke(p);
        }
    }
}
