using ExapmleCRUD_EFCore.Context;
using ExapmleCRUD_EFCore.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ExapmleCRUD_EFCore
{
    public class Program
    {
        static void Main(string[] args)
        {
            // CreateCategory();

            // AddProduct(1, "Lenovo", 1550);
            // AddProduct(1, "Acer", 1250);

            //DeleteProduct(2);

            //DeleteCategory(1);

            /*
                Serh:
                Include istifade edirik cunki Category ile birlikde onun daxilindeki Product da silir
            */
        }

        static void CreateCategory()
        {
            using (var context = new AppDbContext())
            {
                var category = new Category
                {
                    Name = "Notebooks"
                };

                context.Categories.Add(category);
                context.SaveChanges();
            }
        }

        static void AddProduct(int categoryId, string name, decimal price)
        {
            using (var context = new AppDbContext())
            {
                var category = context.Categories.Find(categoryId);

                if (category == null)
                {
                    Console.WriteLine("Kateqoriya tapilmadi.");
                }
                else
                {
                    var product = new Product
                    {
                        Name = name,
                        Price = price,
                        CategoryId = categoryId
                    };

                    context.Products.Add(product);
                    context.SaveChanges();
                }

            }

        }

        static void DeleteProduct(int productId)
        {
            using (var context = new AppDbContext())
            {
                var product = context.Products.Find(productId);

                if (product == null)
                {
                    Console.WriteLine("Mehsul tapilmadi");
                }
                else
                {
                    context.Products.Remove(product);
                    context.SaveChanges();

                }

            }
        }

        static void DeleteCategory(int categoryId)
        {
            using (var context = new AppDbContext())
            {
                var category = context.Categories
                    .Include(c => c.Products)
                    .FirstOrDefault(c => c.Id == categoryId);

                if (category == null)
                {
                    Console.WriteLine("Kateqoriya tapilmadi.");
                }
                else
                {
                    context.Categories.Remove(category);
                    context.SaveChanges();
                }
            }
        }
    }
}