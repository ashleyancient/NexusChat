using System.Windows;
using System.Windows.Controls;

namespace NexusChat.Views.Controls;

public partial class AvatarControl : UserControl
{
    public AvatarControl()
    {
        InitializeComponent();
    }

    public static readonly DependencyProperty GradientStartProperty =
        DependencyProperty.Register(nameof(GradientStart), typeof(string), typeof(AvatarControl), new PropertyMetadata("#7B61FF"));

    public static readonly DependencyProperty GradientEndProperty =
        DependencyProperty.Register(nameof(GradientEnd), typeof(string), typeof(AvatarControl), new PropertyMetadata("#00D4FF"));

    public static readonly DependencyProperty InitialsProperty =
        DependencyProperty.Register(nameof(Initials), typeof(string), typeof(AvatarControl), new PropertyMetadata("?"));

    public static readonly DependencyProperty IsOnlineProperty =
        DependencyProperty.Register(nameof(IsOnline), typeof(bool), typeof(AvatarControl), new PropertyMetadata(false));

    public static readonly DependencyProperty InitialsSizeProperty =
        DependencyProperty.Register(nameof(InitialsSize), typeof(double), typeof(AvatarControl), new PropertyMetadata(14d));

    public string GradientStart { get => (string)GetValue(GradientStartProperty); set => SetValue(GradientStartProperty, value); }
    public string GradientEnd { get => (string)GetValue(GradientEndProperty); set => SetValue(GradientEndProperty, value); }
    public string Initials { get => (string)GetValue(InitialsProperty); set => SetValue(InitialsProperty, value); }
    public bool IsOnline { get => (bool)GetValue(IsOnlineProperty); set => SetValue(IsOnlineProperty, value); }
    public double InitialsSize { get => (double)GetValue(InitialsSizeProperty); set => SetValue(InitialsSizeProperty, value); }
}
