using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using Microsoft.Extensions.DependencyInjection;
using RestSharp;
using SHHSPostClient.Models;
using SHHSPostClient.Models.ShhsPostApi;
using SHHSPostClient.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;

namespace SHHSPostClient.Views
{
    public partial class QueryPageView : ContentPage
    {
        private readonly ShhsPostApiService _shhsPostApiService;
        private PostMetadata ShhsPostMetadata;
        private readonly Dictionary<string, string> _schoolNames = new();
        private ObservableCollection<string> Districts = new ObservableCollection<string>();
        private ObservableCollection<string> FromDistricts { get { return Districts; } } // = new ObservableCollection<string>();
        private ObservableCollection<School> FromSchools = new ObservableCollection<School>();
        private ObservableCollection<string> ToDistricts { get { return Districts; } } // = new ObservableCollection<string>();
        private ObservableCollection<School> ToSchools = new ObservableCollection<School>();
        public QueryPageView()
        {
            InitializeComponent();

            CheckIsSubmitAvaliable();

            //FromDistrictComboBox.DisplayMemberBinding = new Avalonia.Data.Binding("Name");
            FromDistrictComboBox.ItemsSource = FromDistricts;
            FromSchoolComboBox.DisplayMemberBinding = new Avalonia.Data.Binding("Name");
            FromSchoolComboBox.ItemsSource = FromSchools;
            //ToDistrictComboBox.DisplayMemberBinding = new Avalonia.Data.Binding("Name");
            ToDistrictComboBox.ItemsSource = ToDistricts;
            ToSchoolComboBox.DisplayMemberBinding = new Avalonia.Data.Binding("Name");
            ToSchoolComboBox.ItemsSource = ToSchools;


            _shhsPostApiService = App.Services.GetRequiredService<ShhsPostApiService>();
        }
        private bool CheckIsSubmitAvaliable()
        {
            var cycleId = CycleTextbox.Text;
            var fromSchool = FromSchoolComboBox.SelectedItem;
            var toSchool = ToSchoolComboBox.SelectedItem;
            if (string.IsNullOrEmpty(cycleId) ||
                fromSchool is null ||
                toSchool is null
                )
            {
                //有未填写部分
                QuerySubmitButton.IsEnabled = false;
                return false;
            }
            QuerySubmitButton.IsEnabled = true;
            return true;
        }
        private async void QuerySubmitButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var cycleId = CycleTextbox.Text;
            var fromSchool = FromSchoolComboBox.SelectedItem as School;
            var toSchool = ToSchoolComboBox.SelectedItem as School;
            var routes = await _shhsPostApiService.GetRoutesAsync(cycleId,
            fromSchool.Id,
            toSchool.Id
            );
            //错误返回判断后补
            //以下默认成功
            var routesData = routes.Data;
            List<Projection> projection = new();
            foreach (var currentRoute in routesData.Routes)
            {
                if (currentRoute.Cycle == cycleId)
                {
                    //此时为当前所选轮次的routes
                    var currentRouteId = currentRoute.Id;
                    if (currentRouteId is null)
                    {
                        //当前轮次暂无记录
                        projection = routesData.VirtualProjection;
                    }
                    else
                    {
                        //有记录
                        projection = routesData.Projections[currentRouteId];
                    }
                    break;
                }
            }
            if (this.FindAncestorOfType<NavigationPage>() is not { IsNavigating: false } navigation)
            {
                return;
            }

            var routeDetailPage = new RouteDetailPageView()
            {
                Steps = projection[0].Steps.Select(ToStepCard).ToList()
            };
            await navigation.PushAsync(routeDetailPage);
        }

        private RouteStepCardInfo ToStepCard(Step step)
        {
            var schoolId = step.School ?? string.Empty;
            return new RouteStepCardInfo
            {
                Date = step.Date,
                Done = step.Done,
                Label = step.Label,
                SchoolName = _schoolNames.GetValueOrDefault(schoolId, schoolId),
                Source = step.Source
            };
        }

        private async void ContentPage_Loaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var metadata = await _shhsPostApiService.GetMetadataAsync();
            ShhsPostMetadata = metadata.Data;

            _schoolNames.Clear();
            foreach (var school in ShhsPostMetadata.Schools)
            {
                if (!string.IsNullOrWhiteSpace(school.Id) && !string.IsNullOrWhiteSpace(school.Name))
                {
                    _schoolNames[school.Id] = school.Name;
                }
            }

            GetAllDistricts();
            CycleTextbox.Text = ShhsPostMetadata.Cycle;

        }
        private void GetAllDistricts()
        {
            Districts.Clear();
            foreach (var district in ShhsPostMetadata.Schools
                         .Select(s => s.District)
                         .Where(d => !string.IsNullOrWhiteSpace(d))
                         .Distinct())
            {
                Districts.Add(district);
            }
        }
        private void SetEligibleSchoolChoices(ObservableCollection<School> schools, string district)
        {
            schools.Clear();
            schools.Add(new School { Id = "OPTION_SEARCH_SCHOOL", Name = "🔍搜索学校..." });
            foreach (var school in ShhsPostMetadata.Schools)
            {
                if (school.District == district)
                {
                    schools.Add(school);
                }
            }

        }
        private async Task<School> GetSelectedSchoolAsync(ComboBox comboBox)
        {
            if (comboBox.SelectedItem is School selectedSchool)
            {
                if (selectedSchool.Id == "OPTION_SEARCH_SCHOOL")//如果选择了搜索学校选项
                {
                    comboBox.SelectedItem = null;//强迫症这一块
                    var mainView = this.FindAncestorOfType<MainView>();
                    var dialog = new ChooseSchoolDialogView();
                    var dialogSelectedSchool = await mainView.ShowDialogAsync<School>(dialog);
                    return dialogSelectedSchool;
                }
                else
                {
                    return selectedSchool;
                }
            }
            return null;
        }
        private async void FromSchoolComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            await GetSelectedSchoolAsync(FromSchoolComboBox);
            CheckIsSubmitAvaliable();
        }

        private void FromDistrictComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            SetEligibleSchoolChoices(FromSchools, FromDistrictComboBox.SelectedValue.ToString());
            CheckIsSubmitAvaliable();
        }

        private void ToDistrictComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            SetEligibleSchoolChoices(ToSchools, ToDistrictComboBox.SelectedValue.ToString());
            CheckIsSubmitAvaliable();
        }

        private async void ToSchoolComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            await GetSelectedSchoolAsync(ToSchoolComboBox);
            CheckIsSubmitAvaliable();
        }
    }
}