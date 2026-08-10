using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.Pessoas
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoaController : ControllerBase
    {
        private readonly PessoaService _service;

        public PessoaController(PessoaService service)
        {
            _service = service;
        }

        // POST api/pessoa
        [HttpPost]
        public async Task<IActionResult> Cadastrar([FromBody] PessoaRequestDto dto)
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
            catch (InvalidOperationException erro)
            {
                return Conflict(erro.Message);
            }
            catch (Exception erro)
            {
                return StatusCode(500, $"Erro interno: {erro.Message}");
            }
        }

        // GET api/pessoa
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

        // DELETE api/pessoa/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                await _service.ExcluirAsync(id);
                return Ok("Pessoa excluída com sucesso.");
            }
            catch (KeyNotFoundException erro)
            {
                return NotFound(erro.Message);
            }
            catch (Exception erro)
            {
                return StatusCode(500, $"Erro interno: {erro.Message}");
            }
        }
    }
}