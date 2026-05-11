using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AICyberSecurityChatBot.Models;
using AICyberSecurityChatBot.Services;

namespace AICyberSecurityChatBot.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly CyberSecAiService _aiService;

       
        public ChatController(CyberSecAiService aiService)
        {
            _aiService = aiService;
        }

        [HttpPost]
        public async Task<IActionResult> AskQuestion([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty.");
            }

            var reply = await _aiService.GetCyberSecResponseAsync(request.Message);

            return Ok(new { response = reply });
        }
    }
}