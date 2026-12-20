using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Material3.Avalonia.Controls;
using SHHSPostClient.Models.ShhsPostApi;
using SHHSPostClient.Services;
using System;

namespace SHHSPostClient.Views;

public partial class ChooseSchoolDialogView : UserControl, IDialogContent<School>
{
    public event Action<School?>? CloseRequested;
    public ChooseSchoolDialogView()
    {
        InitializeComponent();
    }

    private void ConfirmButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        CloseRequested?.Invoke(null); // Replace with the actual selected school ID
    }

    private void CancelButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        CloseRequested?.Invoke(null);
    }
}