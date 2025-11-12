using Microsoft.AspNetCore.Mvc;
using SynapseSupport.Services;

namespace SynapseSupport.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AIController : ControllerBase
    {
        private readonly AIService _aiService;

        public AIController(AIService aiService)
        {
            _aiService = aiService;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                return BadRequest("O prompt não pode estar vazio.");

            var resposta = await _aiService.AskAsync(prompt);
            return Ok(resposta);
        }

        /// <summary>
        /// Envia uma descrição de problema técnico e obtém uma sugestão.
        /// </summary>
        [HttpPost("suggestion")]
        public async Task<IActionResult> Suggestion([FromBody] string descricao)
        {
            if (string.IsNullOrWhiteSpace(descricao))
                return BadRequest("A descrição não pode estar vazia.");

            var resposta = await _aiService.GetSuggestionAsync(descricao);
            return Ok(resposta);
        }
    }
}
