using System.Windows;
using XcomXPiratezTrainer.Services;
using XcomXPiratezTrainer.ViewModels;

namespace XcomXPiratezTrainer;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        ISaveFileService saveFileService = new SaveFileService();
        IFilePickerService filePickerService = new FilePickerService();
        var saveViewerViewModel = new SaveViewerViewModel();
        var mainWindowViewModel = new MainWindowViewModel(saveFileService, filePickerService, saveViewerViewModel);

        var mainWindow = new MainWindow
        {
            DataContext = mainWindowViewModel
        };
        mainWindow.Show();
    }
}
