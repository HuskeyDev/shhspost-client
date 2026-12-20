using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace SHHSPostClient.Views;

public partial class DialogContainerView : Grid
{
    public DialogContainerView()
    {
        InitializeComponent();
    }

    private void DialogScrim_Loaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        DialogScrim.IsOpen = true;
    }
}