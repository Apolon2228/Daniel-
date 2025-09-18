using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GPT
{
    public class ChatHistoryItem
    {
        public string User { get; set; }
        public string Assistant { get; set; }
        public List<OllamaClient.Message> FullChat { get; set; } = new List<OllamaClient.Message>();
    }
}
