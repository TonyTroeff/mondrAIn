using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MondrAIn.App.Services;
using MondrAIn.Core.Models;

namespace MondrAIn.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IFileDialogService _fileDialogService;
    private readonly IImageLoaderService _imageLoaderService;
    private readonly IPreviewImageFactory _previewImageFactory;

    [ObservableProperty]
    private BitmapSource? _previewImage;

    public PixelGrid? SourceImage { get; private set; }

    public MainViewModel(
        IFileDialogService fileDialogService,
        IImageLoaderService imageLoaderService,
        IPreviewImageFactory previewImageFactory)
    {
        _fileDialogService = fileDialogService;
        _imageLoaderService = imageLoaderService;
        _previewImageFactory = previewImageFactory;
    }

    [RelayCommand]
    private void UploadImage()
    {
        var filePath = _fileDialogService.PickImageFile();
        if (filePath is null)
        {
            return;
        }

        var grid = _imageLoaderService.LoadFromFile(filePath);
        SourceImage = grid;
        PreviewImage = _previewImageFactory.Create(grid);
    }
}
