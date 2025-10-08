using ArticulosApi.Models;

namespace ArticulosApi.Repositorio
{
    public interface IArticuloRepositorio
    {
        IEnumerable<Articulo> GetArticulos();
        Articulo GetArticuloById(int id);
        void CrearArticulo(Articulo articulo);
        void ActualizarArticulo(Articulo articulo);
        void EliminarArticulo(int id);
        

    }
}
