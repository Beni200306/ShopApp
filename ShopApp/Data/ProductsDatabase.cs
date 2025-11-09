using ShopApp.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Data
{
    public class ProductsDatabase : IProductsDatabase
    {
        SQLite.SQLiteOpenFlags Flags =
        SQLite.SQLiteOpenFlags.ReadWrite|SQLite.SQLiteOpenFlags.Create;

        string databasePath =
            Path.Combine(FileSystem.Current.AppDataDirectory, "products.db3");

        SQLiteAsyncConnection database;

        public ProductsDatabase()
        {
            database = new SQLiteAsyncConnection(databasePath, Flags);
            database.CreateTableAsync<Product>().Wait();
        }

        public async Task CreateProductAsync(Product product)
        {
            await database.InsertAsync(product);
        }

        public async Task DeleteProductAsync(Product product)
        {
            await database.DeleteAsync(product);
        }

        public async Task<Product> GetProductAsync(int id)
        {
            return await database.Table<Product>().FirstOrDefaultAsync(p=>p.Id==id);
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            return await database.Table<Product>().ToListAsync();
        }

        public async Task UpdateProductAsync(Product product)
        {
            await database.UpdateAsync(product);
        }
    }
}
