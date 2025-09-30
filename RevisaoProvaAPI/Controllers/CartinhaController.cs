using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RevisaoProvaAPI.Models;
using RevisaoProvaAPI.Repositories;


namespace RevisaoProvaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartinhaController : ControllerBase
    {
        private readonly ICartinhaRepository _repository;

        public CartinhaController(ICartinhaRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        public IActionResult Post([FromBody] Crianca crianca)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _repository.AdicionarCartinha(crianca);
            return Ok(new { message = "Cartinha recebida com sucesso!" });
        }

        [HttpGet]
        public IActionResult Get()
        {
            var cartinhas = _repository.ListarCartinhas();
            return Ok(cartinhas);
        }
    }
}