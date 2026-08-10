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
        public async Task<IActionResult> Cadastrar([FromBody] TransacaoRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var resultado = await _service.CadastrarAsync(dto);
                return Ok(resultado);
            }
            catch (ArgumentException erro)
            {
                return BadRequest(erro.Message);
            }
            catch (KeyNotFoundException erro)
            {
                return NotFound(erro.Message);
            }
            catch (InvalidOperationException erro)
            {
                return BadRequest(erro.Message);
            }
            catch (Exception erro)
            {
                return StatusCode(500, $"Erro interno: {erro.Message}");
            }
        }

        // GET api/transacoes
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            try
            {
                var resultado = await _service.ListarAsync();
                return Ok(resultado);
            }
            catch (Exception erro)
            {
                return StatusCode(500, $"Erro interno: {erro.Message}");
            }
        }
    }
}