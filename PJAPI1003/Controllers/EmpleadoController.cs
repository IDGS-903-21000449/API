using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PJAPI1003.Data;
using PJAPI1003.Models.catEmpleado;

namespace PJAPI1003.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly clsCatEmpleadosData _objEmpleadoData;

        public EmpleadoController(clsCatEmpleadosData objEmpleadoData)
        {
            _objEmpleadoData = objEmpleadoData;
        }

        [HttpGet]

        public async Task<IActionResult> listar()
        {
            List<clsCatEmpleado> Lista = await _objEmpleadoData.ListaEmpleados();
                return StatusCode(StatusCodes.Status200OK, Lista);
        }

        [HttpGet("{IdEmpleado}")]
        public async Task<IActionResult> obtener(int IdEmpleado)
        {
            clsCatEmpleado objEmpleado = await _objEmpleadoData.ObtenerEmpleado(IdEmpleado);
                return StatusCode(StatusCodes.Status200OK, objEmpleado);
        }


        [HttpPost]
        public async Task<IActionResult> crear([FromBody] clsCatEmpleado pobjEmpleado) 
        {
            bool respuesta = await _objEmpleadoData.CrearEmpleado(pobjEmpleado);
            return StatusCode(StatusCodes.Status200OK, new {isSuccess = respuesta });
        }


        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] clsCatEmpleado pobjEmpleado)
        {
            bool respuesta = await _objEmpleadoData.EditarEmpleado(pobjEmpleado);
            return StatusCode(StatusCodes.Status200OK, new { isSuccess = respuesta });
        }

        [HttpDelete("{IdEmpleado}")]
        public async Task<IActionResult> Eliminar(int IdEmpleado)
        {
            bool respuesta = await _objEmpleadoData.EliminarEmpleado(IdEmpleado);
            return StatusCode(StatusCodes.Status200OK, new { isSuccess = respuesta });
        }


    }
}
