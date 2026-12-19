using CommunityToolkit.Mvvm.ComponentModel;

namespace ItemDatabaser.Helpers;

public partial class NotificationViewModel : ObservableObject
{
    public string Message   { get; private set; } = "";

    public bool   IsInfo    { get; private set; } = true;
    public bool   IsOk      { get; private set; } = false;
    public bool   IsError   { get; private set; } = false;

    public bool   IsConfirm { get; private set; } = false;
    public bool   IsActive  { get; private set; } = true;
    public bool   Result    { get; set; } = false;

    public NotificationViewModel(string message, string type = "info")
    {
        Message = message;
        LinkType(type);
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private void LinkType(string type)
    {
        if(type == "info") return;
        type = type.ToLower();
        switch (type)
        {
            case "confirm":
                IsConfirm = true;
                IsInfo = false;
                break;
            case "ok":
                IsOk = true;
                break;
            case "error":
                IsError = true;
                break;
            default:
                throw new System.Exception("[NotificationViewModel] LinkType() => invalid notification type!");
        }
    }
}