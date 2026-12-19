using Avalonia;
using Avalonia.Controls.Primitives;

namespace ItemDatabaser.Helpers;

public partial class NotificationPanel : TemplatedControl
{
    public static readonly StyledProperty<NotificationService> ServiceProperty = AvaloniaProperty.Register<NotificationPanel, NotificationService>(nameof(Service));
    public NotificationService Service { get => GetValue(ServiceProperty); set => SetValue(ServiceProperty, value); }
}