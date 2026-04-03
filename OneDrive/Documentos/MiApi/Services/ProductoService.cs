using MiApi.Interfaces;
using MiApi.Models;

namespace MiApi.Services
{
    public class ProductoService : IProductoService
    {
        private static List<Producto> productos = new List<Producto>();

        public List<Producto> GetAll() => productos;

        public Producto GetById(int id)
        {
#pragma warning disable CS8603 // Posible tipo de valor devuelto de referencia nulo
            return productos.FirstOrDefault(p => p.Id == id);
#pragma warning restore CS8603 // Posible tipo de valor devuelto de referencia nulo
        }

        public Producto Create(Producto producto)
        {
#pragma warning disable CS8603 // Posible tipo de valor devuelto de referencia nulo
            producto.Id = productos.Count + 1;
            productos.Add(producto);
            return producto;
        }

        public Producto Update(int id, Producto producto)
        {
            var existente = GetById(id);
            if (existente == null) return null;

            existente.Nombre = producto.Nombre;
            existente.Precio = producto.Precio;
            return existente;
        }

        public bool Delete(int id)
        {
            var producto = GetById(id);
            if (producto == null) return false;

            productos.Remove(producto);
            return true;
        }
    }
}