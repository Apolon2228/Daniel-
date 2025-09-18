using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace GPT
{
    public class OllamaClient
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private const string Url = "http://localhost:11434/api/chat";
        private readonly List<Message> _chatHistory = new List<Message>();

        public async Task<string> SendMessageAsync(string userPrompt)
        {
            if (!_chatHistory.Any(m => m.role == "system"))
            {
                _chatHistory.Insert(0, new Message
                {
                    role = "system",
                    content = "Всегда отвечай только на русском языке, даже если вопрос задан на другом языке."
                });
            }

            _chatHistory.Add(new Message
            {
                role = "user",
                content = userPrompt
            });

            var requestBody = new
            {
                model = "mistral",
                messages = _chatHistory,
                stream = false
            };

            var content = new StringContent(
                JsonConvert.SerializeObject(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync(Url, content);
            var result = await response.Content.ReadAsStringAsync();

            dynamic json = JsonConvert.DeserializeObject(result);
            string assistantReply = json?.message?.content ?? "Нет ответа";

            _chatHistory.Add(new Message
            {
                role = "assistant",
                content = assistantReply
            });

            return assistantReply;
        }

        public List<Message> GetChatHistoryCopy()
        {
            return _chatHistory.Select(m => new Message
            {
                role = m.role,
                content = m.content
            }).ToList();
        }

        public void SetChatHistory(List<Message> history)
        {
            _chatHistory.Clear();
            _chatHistory.AddRange(history);
        }

        public void ClearHistory()
        {
            _chatHistory.Clear();
        }

        public class Message
        {
            public string role { get; set; }
            public string content { get; set; }
        }
    }
}
