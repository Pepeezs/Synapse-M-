using SynapseSupport.Data;
using SynapseSupport.Models;
using System.Text;
using System.Text.Json;

namespace SynapseSupport.Services
{
    public class AIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly AppDbContext _db;
        private readonly string _model;

        public AIService(HttpClient httpClient, IConfiguration config, AppDbContext db)
        {
            _httpClient = httpClient;
            _config = config;
            _db = db;

            var apiKey = _config["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI:ApiKey não configurada");
            _model = _config["OpenAI:Model"] ?? "gpt-3.5-turbo";

            _httpClient.DefaultRequestHeaders.Authorization = new("Bearer", apiKey);
        }

        public async Task<string> GetSuggestionAsync(string descricao, int? ticketId = null)
        {
            var prompt = $"""
                Você é um técnico de suporte experiente.
                Analise o problema descrito e sugira uma solução clara e objetiva em até 3 passos.

                Problema: {descricao}

                Responda apenas a solução, sem introdução.
                """;

            return await AskAsync(prompt, ticketId);
        }

        public async Task<string> AskAsync(string prompt, int? ticketId = null)
        {
            var requestBody = new
            {
                model = _model,
                messages = new[] { new { role = "user", content = prompt } },
                max_tokens = 400,
                temperature = 0.7
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Erro da OpenAI ({response.StatusCode}): {error}");
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(json);
            var reply = result.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "Sem resposta.";

            try
            {
                _db.AILogs.Add(new AILog
                {
                    Prompt = prompt,
                    Resposta = reply,
                    TicketId = ticketId
                });
                await _db.SaveChangesAsync();
            }
            catch
            {

            }

            return reply;
        }
    }
}
