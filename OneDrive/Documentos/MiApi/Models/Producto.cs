namespace MiApi.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public double Precio { get; set; }
    }
}