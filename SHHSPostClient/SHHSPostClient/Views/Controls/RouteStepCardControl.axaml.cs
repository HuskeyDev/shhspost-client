using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Material3.Avalonia.Icons;
using System;

namespace SHHSPostClient;

public partial class RouteStepCardControl : UserControl
{
    public string StepTitle { set => StepTitleTxt.Text = value; get => StepTitleTxt.Text; }
    public string StepContent { set => StepContentTxt.Text = value; get => StepContentTxt.Text; }
    private int _stepIndex;
    public int StepIndex { set { _stepIndex = value; if (State == 1) { StepAvatar.Text = value.ToString(); } } get => _stepIndex; }
    public string StepTimeText { set => TimeTxt.Text = value; get => TimeTxt.Text; }
    private int _state;
    public int State
    {
        set
        {
            AvatarIcon.IsVisible = false;
            StepAvatar.Text = "";
            switch (value)
            {
                case 0:
                    StepAvatar.Text = StepIndex.ToString();
                    break;
                case 1:
                    AvatarIcon.Data = MaterialSymbols.Check;
                    AvatarIcon.IsVisible = true;
                    break;
            }
            _state = value;
        }
        get => _state;
    }
    private IDisposable? _backgroundBinding;
    private IDisposable? _foregroundBinding;
    public RouteStepCardControl()
    {
        InitializeComponent();
    }
}