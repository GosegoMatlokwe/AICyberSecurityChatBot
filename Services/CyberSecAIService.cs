using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AICyberSecurityChatBot.Services
{
    public class CyberSecAiService
    {
        private readonly HttpClient _httpClient;
        
        //  PASTE YOUR KEY HERE FOR TESTING, BUT DO NOT PUSH TO GITHUB!
        private readonly string _apiKey = "APIKEYERE"; 

        public CyberSecAiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetCyberSecResponseAsync(string userMessage)
        {
            // The Gemini 1.5 Flash endpoint
            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={_apiKey}";

            // The guardrail prompt to keep the AI strictly on-topic
            var systemPrompt = "You are a strict cybersecurity expert assistant. You only answer questions regarding digital security, phishing, malware, and data protection. If a user asks about anything else, politely decline and steer the conversation back to cybersecurity.";

            // Constructing the exact JSON payload Gemini expects
            var requestBody = new
            {
                system_instruction = new 
                {
                    parts = new[] { new { text = systemPrompt } }
                },
                contents = new[]
                {
                    new { parts = new[] { new { text = userMessage } } }
                }
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(endpoint, content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                using var document = JsonDocument.Parse(responseString);
                
                // Navigating Gemini's JSON response tree to extract the raw text
                return document.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text").GetString();
            }

            return "Error: Unable to connect to the secure server at this time.";
        }
    }
}