using Avalonia.Controls;
using Avalonia.Threading;
using SHHSPostClient.Services;
using System;
using System.Threading.Tasks;

namespace SHHSPostClient.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();

        BottomNavigationBar.SelectionChanged += NavigationBar_SelectionChanged;

        BottomNavigationBar.SelectedIndex = 0;
    }

    public Task<TResult?> ShowDialogAsync<TResult>(UserControl dialog, bool dismissOnScrim = true)
    {
        var tcs = new TaskCompletionSource<TResult?>();

        var dialogContainer = new DialogContainerView();

        void Close(TResult? result)
        {
            dialogContainer.DialogScrim.IsOpen = false;
            tcs.TrySetResult(result);

            DispatcherTimer.RunOnce(() => DialogBox.Children.Remove(dialogContainer),
                                    TimeSpan.FromMilliseconds(250));

        }

        if (dialog is IDialogContent<TResult> content)
        {
            content.CloseRequested += Close;
        }
        if (dismissOnScrim)
        {
            dialogContainer.DialogScrim.Dismissed += (_, _) => Close(default);
        }

        dialogContainer.Children.Add(dialog);
        DialogBox.Children.Add(dialogContainer);

        return tcs.Task;
    }

    private void NavigationBar_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is ListBox navigation)
        {
            var currentPageIndex = navigation.SelectedIndex;
            TopAppBar.IsVisible = currentPageIndex != 2;
            switch (currentPageIndex)
            {
                case 0:
                    PageNavigation.Content = new HomePageView();
                    break;
                case 1:
                    PageNavigation.Content = new QueryPageView();
                    break;
            }
        }
    }
}
