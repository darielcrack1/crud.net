using MiApi.Models;

namespace MiApi.Interfaces
{
    public interface IProductoService
    {
        List<Producto> GetAll();
        Producto GetById(int id);
        Producto Create(Producto producto);
        Producto Update(int id, Producto producto);
        bool Delete(int id);
    }
}