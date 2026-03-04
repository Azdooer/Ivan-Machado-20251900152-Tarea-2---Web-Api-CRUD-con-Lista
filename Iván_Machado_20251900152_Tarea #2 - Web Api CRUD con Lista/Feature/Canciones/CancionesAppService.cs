using Iván_Machado_20251900152_Tarea__2___Web_Api_CRUD_con_Lista.Entities;
using System.Xml.Linq;

namespace Iván_Machado_20251900152_Tarea__2___Web_Api_CRUD_con_Lista.Feature.Canciones
{
    public class CancionesAppService
    {
        private List<Cancion> canciones = new List<Cancion>();
        public CancionesAppService()
        {
            Cancion cancion1 = new Cancion();
            cancion1.Id = 1;
            cancion1.NombreCancion = "Nose";
            cancion1.Artistas = "Alina Valladares";
            cancion1.Duracion = "0301200612398";
            cancion1.FechaLanzamiento = new DateTime(2006, 04, 10);
            cancion1.Genero = "56981124";
            canciones.Add(cancion1);

            Cancion cancion2 = new Cancion();
            cancion2.Id = 2;
            cancion2.NombreCancion = "Nose";
            cancion2.Artistas = "Alina Valladares";
            cancion2.Duracion = "0301200612398";
            cancion2.FechaLanzamiento = new DateTime(2006, 04, 10);
            cancion2.Genero = "56981124";
            canciones.Add(cancion2);

            Cancion cancion3 = new Cancion();
            cancion3.Id = 3;
            cancion3.NombreCancion = "Nose";
            cancion3.Artistas = "Alina Valladares";
            cancion3.Duracion = "0301200612398";
            cancion3.FechaLanzamiento = new DateTime(2006, 04, 10);
            cancion3.Genero = "56981124";
            canciones.Add(cancion3);
        }
        public List<Cancion> ObtenerCanciones()
        {
            return canciones;
        }

        // Metodo para obtener Cancion por ID
        public Cancion ObtenerCancionPorId(int id)
        {
            return canciones.Where(x => x.Id == id).First();
        }

        // Metodo para agregar una nueva Cancion
        public List<Cancion> GuadarCancion(Cancion cancion)
        {
            canciones.Add(cancion);
            return canciones;
        }

        // Metodo para actualizar una cancion existente
        public List<Cancion> ActualizarCancion(Cancion cancion)
        {
            Cancion? cancionExistente =
                canciones.Where(x => x.Id == cancion.Id).FirstOrDefault();

            // En caso de no encontrarse, retornar
            if (cancionExistente == null)
            {
                return new List<Cancion>();
            }

            // En caso de encontrar un registro
            cancionExistente.Id = cancion.Id;
            cancionExistente.NombreCancion = cancion.NombreCancion;
            cancionExistente.Artistas = cancion.Artistas;
            cancionExistente.Duracion = cancion.Duracion;
            cancionExistente.Genero = cancion.Genero;
            cancionExistente.FechaLanzamiento = cancion.FechaLanzamiento;

            return canciones;
        }
        public List<Cancion> EliminarCancion(int id)
        {
            Cancion? cancion = canciones.FirstOrDefault(x => x.Id == id);

            if (cancion == null)
                return canciones;

            canciones.Remove(cancion);
            return canciones;
        }
    }
}
