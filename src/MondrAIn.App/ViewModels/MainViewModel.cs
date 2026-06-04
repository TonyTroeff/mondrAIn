using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MondrAIn.App.Services;
using MondrAIn.Core.Models;
using MondrAIn.Core.Transformations;

namespace MondrAIn.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IFileDialogService _fileDialogService;
    private readonly IImageLoaderService _imageLoaderService;
    private readonly IPreviewImageFactory _previewImageFactory;

    [ObservableProperty]
    private BitmapSource? _previewImage;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ApplyGrayscaleCommand))]
    private bool _hasSourceImage;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RevertCommand))]
    private bool _hasAppliedTransformation;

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
        HasSourceImage = true;
        HasAppliedTransformation = false;
        PreviewImage = _previewImageFactory.Create(grid);
    }

    [RelayCommand(CanExecute = nameof(CanApplyGrayscale))]
    private void ApplyGrayscale()
    {
        if (SourceImage is null)
        {
            return;
        }

        var grayscale = GrayscaleTransform.Apply(SourceImage);
        PreviewImage = _previewImageFactory.Create(grayscale);
        HasAppliedTransformation = true;
    }

    [RelayCommand(CanExecute = nameof(CanRevert))]
    private void Revert()
    {
        if (SourceImage is null)
        {
            return;
        }

        PreviewImage = _previewImageFactory.Create(SourceImage);
        HasAppliedTransformation = false;
    }

    private bool CanApplyGrayscale() => HasSourceImage;

    private bool CanRevert() => HasAppliedTransformation;
}
