using System.Windows;
using AEAutoSave.UI;

namespace AEAutoSave;

public partial class MainWindow
{
    private void OpenIntegration(
        object sender,
        RoutedEventArgs e)
    {
        var dialog = new IntegrationWindow(
            settings.Language == "en")
        {
            Owner = this
        };

        dialog.ShowDialog();
    }
}