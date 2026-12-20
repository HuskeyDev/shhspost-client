using Avalonia.Controls;
using Avalonia.VisualTree;
using Material3.Avalonia.Icons;
using SHHSPostClient.Models;
using System.Collections.Generic;

namespace SHHSPostClient.Views
{
    public partial class RouteDetailPageView : ContentPage
    {
        public List<RouteStepCardInfo> Steps
        {
            set => RouteSteps.Steps = value;
        }
        public bool isFavorited
        {
            set
            {
                _isFavorited = value;
                switch (value)
                {
                    case true:
                        FavoriteButtonIcon.Data = MaterialSymbolsFilled.Star;
                        break;
                    case false:
                        FavoriteButtonIcon.Data = MaterialSymbols.Star;
                        break;
                }
            }
            get => _isFavorited;
        }
        private bool _isFavorited;

        public RouteDetailPageView()
        {
            InitializeComponent();
        }

        private async void NavigationIconButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (Navigation is { CanGoBack: true } navigation)
            {
                await navigation.PopAsync();
            }
        }

        private void FavoriteButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var mainView = this.FindAncestorOfType<MainView>();
            mainView.SnackbarHost.Show("订阅邮路功能正在开发中，敬请期待正式版！");
        }

        private void ShareButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var mainView = this.FindAncestorOfType<MainView>();
            mainView.SnackbarHost.Show("一键分享功能正在开发中，敬请期待正式版！");
        }
    }
}