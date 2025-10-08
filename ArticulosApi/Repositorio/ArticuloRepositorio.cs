using ArticulosApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace ArticulosApi.Repositorio
{
    public class ArticuloRepositorio : IArticuloRepositorio
    {
        private static List<Articulo> listaArticulos = new()
        {
            new Articulo { Id = 1, Nombre = "Teclado", Precio = 15000, Stock = 20 },
            new Articulo { Id = 2, Nombre = "Mouse", Precio = 10000, Stock = 35 }
        };

        public IEnumerable<Articulo> GetArticulos() => listaArticulos;

        public Articulo GetArticuloById(int id) =>
            listaArticulos.FirstOrDefault(a => a.Id == id);

        public void CrearArticulo(Articulo articulo)
        {
            articulo.Id = listaArticulos.Max(a => a.Id) + 1;
            listaArticulos.Add(articulo);
        }

        public void ActualizarArticulo(Articulo articulo)
        {
            var existente = listaArticulos.FirstOrDefault(a => a.Id == articulo.Id);
            if (existente != null)
            {
                existente.Nombre = articulo.Nombre;
                existente.Precio = articulo.Precio;
                existente.Stock = articulo.Stock;
            }
        }

        public void EliminarArticulo(int id)
        {
            var articulo = listaArticulos.FirstOrDefault(a => a.Id == id);
            if (articulo != null)
                listaArticulos.Remove(articulo);
        }
    }
}

