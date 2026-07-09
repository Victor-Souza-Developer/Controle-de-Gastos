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
        public IActionResult Cadastrar(Pessoa pessoa)
        {
            _service.Cadastrar(pessoa);

            return Ok("Pessoa cadastrada com sucesso.");
        }

        // GET api/pessoa
        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_service.Listar());
        }

        // DELETE api/pessoa/1
        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
        {
            _service.Excluir(id);

            return Ok("Pessoa excluída com sucesso.");
        }
    }
}