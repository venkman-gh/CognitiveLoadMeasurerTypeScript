using Microsoft.Maui.Controls;
using System;
using System.ComponentModel;
using CognitiveLoadMeasurer.Presentation.ViewModels;

namespace CognitiveLoadMeasurer.Presentation.Controls;

public partial class EmotivConnectionStatus : ContentView
{
    public EmotivConnectionStatus()
    {
        InitializeComponent();

        BindingContextChanged += OnBindingContextChanged;
    }

    private void OnBindingContextChanged(object sender, EventArgs e)
    {
        if (BindingContext is EmotivControlPanelViewModel vm)
        {
            vm.PropertyChanged += (s, args) =>
            {
                if (args.PropertyName == nameof(vm.IsConnected))
                {
                    AnimateColor(vm.IsConnected);
                }
            };

            // Initial status
            AnimateColor(vm.IsConnected);
        }
    }

    private void AnimateColor(bool isConnected)
    {
        var color = isConnected ? Colors.Green : Colors.Red;
        ConnectionIndicator.Color = color;
    }
}
