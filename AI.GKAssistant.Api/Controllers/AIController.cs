using AI.GKAssistant.Api.Dtos;
using AI.GKAssistant.Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AI.GKAssistant.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AIController : ControllerBase
    {
        private readonly IAIService _aiService;
        public AIController(IAIService aiService)
        {
            _aiService = aiService;
        }
        [HttpPost("ask")]
        public async Task<IActionResult> AskQuestion(AskQuestionRequestDto request)
        {
            var answer = await _aiService.AskQuestionAsync(request.Question);

            return Ok(new AskQuestionResponseDto
            {
                Answer = answer
            });
        }
    }
}
