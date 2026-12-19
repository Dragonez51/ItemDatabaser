using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ItemDatabaser.Helpers;

public partial class NotificationService : ObservableObject
{
    public ObservableCollection<NotificationViewModel> Notifications { get; } = new();

    public void Show(string message, string type = "info", int durationMs = 3000)
    {
        var notification = new NotificationViewModel(message, type);

        Notifications.Add(notification);

        if(durationMs > 0)
        {
           _ = Task.Delay(durationMs).ContinueWith(_ => Dispatcher.UIThread.Post(() => Notifications.Remove(notification)));
        }
    }

    [RelayCommand]
    private void Dismiss(NotificationViewModel notification)
    {
        Notifications.Remove(notification);
    }

    [RelayCommand]
    private void Cancel(NotificationViewModel notification)
    {
        notification.Result = false;
        Show("Action canceled", "error");
        Dismiss(notification);
    }

    [RelayCommand]
    private void Confirm(NotificationViewModel notification)
    {
        notification.Result = true;
        Show("Action confirmed", "ok");
        Dismiss(notification);
    }
}