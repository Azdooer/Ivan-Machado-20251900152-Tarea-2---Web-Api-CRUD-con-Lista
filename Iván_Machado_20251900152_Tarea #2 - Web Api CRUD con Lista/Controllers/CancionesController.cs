using Iván_Machado_20251900152_Tarea__2___Web_Api_CRUD_con_Lista.Entities;
using Iván_Machado_20251900152_Tarea__2___Web_Api_CRUD_con_Lista.Feature.Canciones;
using Microsoft.AspNetCore.Mvc;

namespace Iván_Machado_20251900152_Tarea__2___Web_Api_CRUD_con_Lista.Controllers
{
    [Route("api/CancionesController")]
    [ApiController]
    public class CancionesController : ControllerBase
    {
        private readonly CancionesAppService cancionesAppService;
        public CancionesController()
        {
            cancionesAppService = new CancionesAppService();
        }

        // Endpoint para listar todas las canciones
        [HttpGet("ListarCanciones")]
        public IActionResult ObtenerCanciones()
        {
            List<Cancion> canciones = cancionesAppService.ObtenerCanciones();
            return Ok(canciones);
        }

        // Endpoint para listar canciones por categoria
        [HttpGet]
        [Route("ListarCancionesPorCategoria")]
        public IActionResult ObtenerCancionesPorCategoria()
        {
            return Ok("Canciones por categoria");
        }

        // Endpoint para obtener una cancion por su id
        [HttpGet]
        [Route("ObtenerCancionPorId/{id}")]
        public IActionResult ObtenerCancionPorId([FromRoute] int id)
        {
            return Ok(cancionesAppService.ObtenerCancionPorId(id));
        }

        // Endpoint para agregar una nueva cancion
        [HttpPost]
        [Route("AgregarCancion")]
        public IActionResult GuadarCancion([FromBody] Cancion cancion)
        {
            List<Cancion> canciones = cancionesAppService.GuadarCancion(cancion);
            return Ok(canciones);
        }

        // Endpoint para actualizar una cancion existente
        [HttpPut]
        [Route("ActualizarCancion")]
        public IActionResult ActualizarCancion([FromBody] Cancion cancion)
        {
            List<Cancion> canciones = cancionesAppService.ActualizarCancion(cancion);
            return Ok(canciones);
        }

        [HttpDelete("EliminarPaciente/{id}")]
        public IActionResult EliminarCancion(int id)
        {
            var canciones = cancionesAppService.EliminarCancion(id);
            return Ok(canciones);
        }
    }
}
