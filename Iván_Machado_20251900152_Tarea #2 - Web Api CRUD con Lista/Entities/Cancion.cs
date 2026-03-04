namespace Iván_Machado_20251900152_Tarea__2___Web_Api_CRUD_con_Lista.Entities
{
    public class Cancion
    {
        public int Id { get; set; }
        public string NombreCancion { get; set; }
        public string Artistas { get; set; }
        public string Duracion { get; set; }
        public string Genero { get; set; }
        public DateTime FechaLanzamiento { get; set; }        
    }
}
