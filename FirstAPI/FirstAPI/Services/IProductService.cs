using System.Collections.Generic;

namespace FirstAPI.Services
{
    public interface IProductService
    {
        IEnumerable<string> GetAll();
        string GetById(int id);
        void Add(string product);
        void Update(int id, string product);
        void Delete(int id);

    }
}
