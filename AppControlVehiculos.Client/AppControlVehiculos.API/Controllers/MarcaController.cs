using AppControlVehiculos.Negocio.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppControlVehiculos.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarcaController : ControllerBase
    {
        private readonly IMarcaNegocio _repositorio;
        public MarcaController(IMarcaNegocio repositorio)
        {

            _repositorio = repositorio;

        }//cierre de constructor

        
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var rpta = await _repositorio.Listar();
            return Ok(rpta);
        }//cierre de Listar
    }//cierre de class
}//cierre de namespace
