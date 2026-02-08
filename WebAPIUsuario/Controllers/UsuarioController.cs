using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPIUsuario.Models;

namespace WebAPIUsuario.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly AppDbContext _context; // inyectar el contexto de nuestra conexion
            
        public UsuarioController(AppDbContext context){ //crear un constructor que va recibir la conexion
            _context = context;
        }

        //Luego crear un Metodo que retorne nuestra lista de usuario
        //Se va a trabaja con el tema de asincrono "investigar"
        //Cuando se usa async se trabaja en base a Tareas
        [HttpGet("listar")] //nombre del metodo por lo cual buscaremos
        public async Task<ActionResult<IEnumerable<Usuario>>> ListarUsuario() { //ListarUsuario=nombre del metodo 
            var usuarios = await _context.Usuarios.ToListAsync();
            return Ok(usuarios); //codigo 200 
        }
    }
}
