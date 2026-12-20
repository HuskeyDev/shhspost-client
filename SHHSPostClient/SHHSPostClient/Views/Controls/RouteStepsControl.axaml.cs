using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SHHSPostClient.Models;
using SHHSPostClient.Models.ShhsPostApi;

namespace SHHSPostClient.Views.Controls
{
    public partial class RouteStepsControl : UserControl
    {
        private List<RouteStepCardInfo> _steps = new List<RouteStepCardInfo>();
        public List<RouteStepCardInfo> Steps
        {
            get { return _steps; }
            set
            {
                StepCardsContainer.Children.Clear();
                var i = 1;
                foreach (var step in value)
                {
                    var stepCard = new RouteStepCardControl();
                    stepCard.StepIndex = i;

                    if (step.Done)
                    {
                        stepCard.State = 1;
                        stepCard.StepTitle = step.Label + "(" + step.Source + ")";
                        stepCard.StepTimeText = step.Date?.ToString("yyyy/MM/dd");
                    }
                    else
                    {
                        stepCard.State = 0;
                        stepCard.StepTitle = step.Label;
                    }
                    stepCard.StepContent = step.SchoolName;

                    i++;

                    StepCardsContainer.Children.Add(stepCard);
                }
                _steps = value;
            }
        }
        public RouteStepsControl()
        {
            InitializeComponent();
            Steps = new List<RouteStepCardInfo>();
        }
    }
}