using System.Collections.ObjectModel;
using System.Text.Json;
using VikingIsland.Core.DTOs.Messages.Client;
using VikingIsland.Core.Enums.MessageTypes;
using VikingIsland.Core.Models;
using VikingIsland.MAUI.Services;

namespace VikingIsland.MAUI.Pages;

partial class ChatPage : ContentPage
{
    private ObservableCollection<string> Messages { get; } = [];

    private readonly TcpChatClient _client;

    public ChatPage(TcpChatClient client)
    {
        InitializeComponent();
        
        _client = client;

        MessagesCollectionView.ItemsSource = Messages;
        _client.MessageReceived += OnMessageReceived;
        _client.GameStartedReceived += OnGameStartedReceived;
    }

    private async void Play_Clicked(
        object sender,
        EventArgs e)
    {
        var request = new ClientRequestMessage(
            ClientMessageType.StartGame, 
            null);

        var json = JsonSerializer.Serialize(request);

        await _client.SendMessageAsync(json);
    }
  

    private async void SendButton_Clicked(
        object sender,
        EventArgs e)
    {
        var message = MessageEntry
            .Text?
            .Trim() 
            ?? string.Empty;

        if (string.IsNullOrWhiteSpace(message))
            return;
        
        var request = new ClientRequestMessage(
            ClientMessageType.ChatMessage,
            message
        );

        var json = JsonSerializer.Serialize(request);

        await _client.SendMessageAsync(json);

        MessageEntry.Text = string.Empty;
    }

    private void OnMessageReceived(string message)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Messages.Add(message);
        });
    }

    private void OnGameStartedReceived(GameSession session)
    {
        MainThread.BeginInvokeOnMainThread(async void () =>
        {
            try
            {
                _client.MessageReceived -= OnMessageReceived;
                _client.GameStartedReceived -= OnGameStartedReceived;

                await Navigation.PushAsync(new WorldPage(session , _client));
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Ошибка открытия карты", ex.Message, "ОК");
            }
        });
        
    }
}