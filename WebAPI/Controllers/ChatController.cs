using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using Business.Concrete;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly ChatManager _chatManager;

        public ChatController(IConfiguration configuration)
        {
            var apiKey = configuration["OpenAI:ApiKey"];
            _chatManager = string.IsNullOrEmpty(apiKey) ? new ChatManager() : new ChatManager(apiKey);
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequestDto request)
        {
            if (request == null || string.IsNullOrEmpty(request.Message))
            {
                return BadRequest("Mesaj boş olamaz.");
            }

            var senderId = string.IsNullOrEmpty(request.SenderId) ? "user-default" : request.SenderId;

            // Zekayı çalıştır ve cevabı üret
            var reply = await _chatManager.ProcessMessageAsync(senderId, request.Message);

            return Ok(new { reply = reply });
        }
    }

    // Arayüzden gelecek veri modeli
    public class ChatRequestDto
    {
        public string? SenderId { get; set; } // Her tarayıcı için eşsiz bir kimlik (Örn: "user123")
        public string? Message { get; set; }  // Kullanıcının yazdığı yazı
    }
}