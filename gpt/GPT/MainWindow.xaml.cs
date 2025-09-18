using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace GPT
{
    public partial class MainWindow : Window
    {
        private readonly OllamaClient _ollamaClient = new OllamaClient();
        private readonly List<ChatHistoryItem> _history = new List<ChatHistoryItem>();

        public MainWindow()
        {
            InitializeComponent();
            HistoryList.ItemsSource = _history;
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            string prompt = PromptBox.Text;
            ResponseText.Text = "Ожидается ответ...";

            if (string.IsNullOrWhiteSpace(prompt))
            {
                MessageBox.Show("Введите запрос перед отправкой.", "Пустой запрос", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string response = await _ollamaClient.SendMessageAsync(prompt);

                // Обновляем текст только с финальным ответом
                ResponseText.Text = $"Пользователь: {prompt} \nАссистент: {response}";

                // Добавление в историю
                _history.Add(new ChatHistoryItem
                {
                    User = prompt,
                    Assistant = response,
                    FullChat = _ollamaClient.GetChatHistoryCopy()
                });

                HistoryList.Items.Refresh();
            }
            catch (Exception ex)
            {
                ResponseText.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void NewChat_Click(object sender, RoutedEventArgs e)
        {
            PromptBox.Text = string.Empty;
            ResponseText.Text = string.Empty;
            _ollamaClient.ClearHistory();
        }

        private void HistoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (HistoryList.SelectedItem is ChatHistoryItem item)
            {
                _ollamaClient.SetChatHistory(item.FullChat);

                var lastUserMessage = item.FullChat.LastOrDefault(m => m.role == "user")?.content;
                PromptBox.Text = lastUserMessage ?? string.Empty;

                var lastAssistantReply = item.FullChat.LastOrDefault(m => m.role == "assistant")?.content;
                ResponseText.Text = lastAssistantReply ?? string.Empty;

                MainTabControl.SelectedIndex = 0; // переключаемся на вкладку "Новый Запрос"
                MessageBox.Show("Диалог загружен. Можете продолжить.", "История", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        
    }

    
}