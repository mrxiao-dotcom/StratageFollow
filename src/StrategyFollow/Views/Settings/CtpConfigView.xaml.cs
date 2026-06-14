using System.Windows;
using StrategyFollow.ViewModels;
using MessageBox = System.Windows.MessageBox;

namespace StrategyFollow.Views.Settings;

public partial class CtpConfigView : Window
{
    public CtpConfigView()
    {
        InitializeComponent();
        Loaded += CtpConfigView_Loaded;
    }

    private async void CtpConfigView_Loaded(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("[DEBUG] CtpConfigView_Loaded");
        if (DataContext is CtpConfigViewModel vm)
        {
            System.Diagnostics.Debug.WriteLine("[DEBUG] VM found, calling LoadAsync");
            await vm.LoadAsync();
            System.Diagnostics.Debug.WriteLine($"[DEBUG] LoadAsync done, Profiles.Count = {vm.Profiles.Count}, SelectedProfile = {vm.SelectedProfile?.Name}, IsEditMode = {vm.IsEditMode}, EditingProfile = {vm.EditingProfile?.Name}");
            vm.SetPasswordBox(PasswordBox);
            System.Diagnostics.Debug.WriteLine($"[DEBUG] SetPasswordBox done");
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("[DEBUG] CloseButton_Click");
        Close();
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("[DEBUG] DeleteButton_Click");
        if (DataContext is CtpConfigViewModel vm && vm.SelectedProfile != null)
        {
            var result = MessageBox.Show(
                $"确定要删除配置「{vm.SelectedProfile.Name}」吗？\n\n此操作不可恢复。",
                "确认删除",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                vm.DeleteProfileCommand.Execute(null);
            }
        }
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is CtpConfigViewModel vm && sender is System.Windows.Controls.PasswordBox pb)
        {
            vm.SetPassword(pb.Password);
        }
    }
}
