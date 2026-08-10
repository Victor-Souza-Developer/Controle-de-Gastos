using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.Totais
{
    [ApiController]
    [Route("api/[controller]")]
    public class TotaisController : ControllerBase
    {
        private readonly TotaisService _service;

        public TotaisController(TotaisService service)
        {
            _service = service;
        }

        // GET api/totais
        [HttpGet]
        public async Task<IActionResult> ListarTotais()
        {
            try
            {
                var resultado = await _service.ListarTotaisAsync();
                return Ok(resultado);
            }
            catch (Exception erro)
            {
                return StatusCode(500, $"Erro interno: {erro.Message}");
            }
        }
    }
}