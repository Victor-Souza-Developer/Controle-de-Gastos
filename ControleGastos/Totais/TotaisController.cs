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
        public IActionResult ListarTotais()
        {
            return Ok(_service.ListarTotais());
        }
    }
}