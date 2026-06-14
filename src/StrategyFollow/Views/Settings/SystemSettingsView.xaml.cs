using System.Windows;
using Microsoft.Extensions.Logging;
using StrategyFollow.Services.Config;
using StrategyFollow.ViewModels;

namespace StrategyFollow.Views.Settings;

public partial class SystemSettingsView : Window
{
    public SystemSettingsView()
    {
        InitializeComponent();
        Loaded += SystemSettingsView_Loaded;
    }

    private async void SystemSettingsView_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is SystemSettingsViewModel vm)
        {
            await vm.LoadAsync();
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
