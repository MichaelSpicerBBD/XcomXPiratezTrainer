using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcomXPiratezTrainer.Services;

namespace XcomXPiratezTrainer.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly ISaveFileService _saveFileService;
    private readonly IFilePickerService _filePickerService;

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private string? _currentFilePath;

    public SaveViewerViewModel SaveViewer { get; }

    public MainWindowViewModel(ISaveFileService saveFileService, IFilePickerService filePickerService, SaveViewerViewModel saveViewerViewModel)
    {
        _saveFileService = saveFileService;
        _filePickerService = filePickerService;
        SaveViewer = saveViewerViewModel;
    }

    [RelayCommand]
    private void LoadFile()
    {
        var defaultPath = _filePickerService.GetDefaultSavePath();
        if (defaultPath is null)
        {
            StatusMessage = "Default save path not found. Use Browse.";
            return;
        }

        var files = _filePickerService.GetAvailableSaveFiles(defaultPath);
        if (files.Count == 0)
        {
            StatusMessage = "No save files found.";
            return;
        }

        var file = files[0];
        CurrentFilePath = file;

        try
        {
            var saveGame = _saveFileService.Load(file);
            SaveViewer.SaveGame = saveGame;
            StatusMessage = $"Loaded: {Path.GetFileName(file)}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
    }

    [RelayCommand]
    private void BrowseAndLoadFile()
    {
        var defaultPath = _filePickerService.GetDefaultSavePath();
        var file = _filePickerService.BrowseForSaveFile(defaultPath);

        if (file is null)
            return;

        CurrentFilePath = file;

        try
        {
            var saveGame = _saveFileService.Load(file);
            SaveViewer.SaveGame = saveGame;
            StatusMessage = $"Loaded: {Path.GetFileName(file)}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
    }
}
