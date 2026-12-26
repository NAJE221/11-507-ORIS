using VikingIsland.MAUI.Services;

namespace VikingIsland.MAUI.Pages;

public partial class MainPage : ContentPage
{
    private TcpChatClient _client = new();

    public MainPage()
    {
        InitializeComponent();
    }

    private async void ConnectButton_Clicked(object sender, EventArgs e)
    {
        var userName = UserNameEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(userName))
        {
            await DisplayAlertAsync("Ошибка", "Введите имя пользователя", "ОК");
            return;
        }

        var tcs = new TaskCompletionSource<string?>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        void OnJoined() => tcs.TrySetResult(null);
        void OnFailed(string error) => tcs.TrySetResult(error);

        _client.Joined += OnJoined;
        _client.JoinFailed += OnFailed;

        try
        {
            await _client.ConnectAsync("127.0.0.1", 8888, userName);

            var error = await tcs.Task;
            if (error is not null)
            {
                await DisplayAlertAsync("Ошибка", error, "ОК");
                ResetClient();
                return;
            }

            await Navigation.PushAsync(new ChatPage(_client));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка подключения", ex.Message, "ОК");
            ResetClient();
        }
        finally
        {
            _client.Joined -= OnJoined;
            _client.JoinFailed -= OnFailed;
        }
    }

    private void ResetClient()
    {
        _client.Dispose();
        _client = new TcpChatClient();
    }
}