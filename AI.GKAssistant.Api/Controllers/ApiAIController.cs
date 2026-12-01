using AI.GKAssistant.Api.Dtos;
using AI.GKAssistant.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http;

namespace AI.GKAssistant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApiAIController : ControllerBase
{
    private readonly IApiAIService _apiAIService;

    public ApiAIController(IApiAIService apiAIService)
    {
        _apiAIService = apiAIService;
    }

    [HttpPost("ask-with-gemini")]
    public async Task<ActionResult<AskQuestionResponseDto>> AskQuestionWithGemini([FromBody] AskQuestionRequestDto? request, CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest(new
            {
                Message = "Question is required."
            });
        }

        try
        {
            var answer = await _apiAIService.AskGeminiQuestionAsync(request.Question, cancellationToken);
            return Ok(new AskQuestionResponseDto
            {
                Answer = answer
            });
        }
        catch (HttpRequestException ex) when (ex.StatusCode.HasValue)
        {
            return StatusCode((int)ex.StatusCode.Value, new
            {
                Message = "The Gemini API rejected the request.",
                StatusCode = (int)ex.StatusCode.Value
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode((int)HttpStatusCode.BadGateway, new
            {
                Message = "The Gemini API could not be reached."
            });
        }
    }
}
