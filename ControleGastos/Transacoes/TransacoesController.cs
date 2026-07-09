using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.Transacoes
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransacoesController : ControllerBase
    {
        private readonly TransacaoService _service;

        public TransacoesController(TransacaoService service)
        {
            _service = service;
        }

        // POST api/transacoes
        [HttpPost]
        public IActionResult Cadastrar(Transacao transacao)
        {
            try
            {
                _service.Cadastrar(transacao);

                return Ok("Transação cadastrada com sucesso.");
            }
            catch (Exception erro)
            {
                return BadRequest(erro.Message);
            }
        }

        // GET api/transacoes
        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_service.Listar());
        }
    }
}