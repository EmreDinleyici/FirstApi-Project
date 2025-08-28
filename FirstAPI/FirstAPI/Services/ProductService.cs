using System.Collections.Generic;

namespace FirstAPI.Services
{
    public class ProductService : IProductService
    {

        private static List<string> products = new List<string> { "Telefon", "Tablet", "Laptop" };

        public IEnumerable<string> GetAll() => products;

        public string GetById(int id) => (id < 0 || id >= products.Count) ? null : products[id];

        public void Add(string product) => products.Add(product);

        public void Update(int id, string newProduct)
        {
            if (id >= 0 && id < products.Count)
                products[id] = newProduct;
        }

        public void Delete(int id)
        {
            if (id >= 0 && id < products.Count)
                products.RemoveAt(id);
        }

    }
}
