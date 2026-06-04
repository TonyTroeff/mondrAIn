using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MondrAIn.Core.Models;

namespace MondrAIn.App.Services;

public sealed class AsciiArtRenderer : IAsciiArtRenderer
{
    private const string FontFamilyName = "Consolas";
    private static readonly Brush BackgroundBrush = Brushes.White;
    private static readonly Brush ForegroundBrush = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x1A));

    static AsciiArtRenderer()
    {
        if (ForegroundBrush.CanFreeze)
        {
            ForegroundBrush.Freeze();
        }
    }

    public BitmapSource Render(AsciiArt art, int targetWidth, int targetHeight)
    {
        ArgumentNullException.ThrowIfNull(art);

        if (targetWidth <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(targetWidth), "Target width must be positive.");
        }

        if (targetHeight <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(targetHeight), "Target height must be positive.");
        }

        var cellWidth = (double)targetWidth / art.Columns;
        var cellHeight = (double)targetHeight / art.Rows;
        var fontSize = Math.Max(1.0, cellHeight * 0.85);

        var visual = new DrawingVisual();
        using (var context = visual.RenderOpen())
        {
            context.DrawRectangle(BackgroundBrush, null, new Rect(0, 0, targetWidth, targetHeight));

            for (var row = 0; row < art.Rows; row++)
            {
                for (var column = 0; column < art.Columns; column++)
                {
                    var character = art[column, row].ToString();
                    var formattedText = new FormattedText(
                        character,
                        CultureInfo.InvariantCulture,
                        FlowDirection.LeftToRight,
                        new Typeface(new FontFamily(FontFamilyName), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
                        fontSize,
                        ForegroundBrush,
                        1.0);

                    var x = (column * cellWidth) + ((cellWidth - formattedText.Width) / 2);
                    var y = (row * cellHeight) + ((cellHeight - formattedText.Height) / 2);
                    context.DrawText(formattedText, new Point(x, y));
                }
            }
        }

        var bitmap = new RenderTargetBitmap(targetWidth, targetHeight, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        bitmap.Freeze();
        return bitmap;
    }
}
