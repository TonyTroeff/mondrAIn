using MondrAIn.Core.Models;

namespace MondrAIn.Core.Transformations;

/// <summary>
/// Converts a pixel grid into a grid of ASCII characters by averaging density per block.
/// </summary>
public static class AsciiArtTransform
{
    public const int DefaultBlockSize = 4;

    /// <summary>
    /// Characters ordered from least to most visual density.
    /// </summary>
    public const string DensityRamp = "@#+=-:.";

    public static AsciiArt Apply(PixelGrid source, int blockSize = DefaultBlockSize)
    {
        ArgumentNullException.ThrowIfNull(source);

        if (blockSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(blockSize), "Block size must be positive.");
        }

        var columns = (source.Width + blockSize - 1) / blockSize;
        var rows = (source.Height + blockSize - 1) / blockSize;
        var characters = new char[columns * rows];
        var maxRampIndex = DensityRamp.Length - 1;

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var blockStartX = column * blockSize;
                var blockStartY = row * blockSize;
                var blockEndX = Math.Min(blockStartX + blockSize, source.Width);
                var blockEndY = Math.Min(blockStartY + blockSize, source.Height);

                var densitySum = 0.0;
                var pixelCount = 0;

                for (var y = blockStartY; y < blockEndY; y++)
                {
                    for (var x = blockStartX; x < blockEndX; x++)
                    {
                        var color = source[x, y];
                        densitySum += (color.R + color.G + color.B) / 3.0;
                        pixelCount++;
                    }
                }

                var averageDensity = pixelCount > 0 ? densitySum / pixelCount : 0.0;
                var rampIndex = (int)Math.Round(averageDensity / 255.0 * maxRampIndex);
                rampIndex = Math.Clamp(rampIndex, 0, maxRampIndex);
                characters[(row * columns) + column] = DensityRamp[rampIndex];
            }
        }

        return new AsciiArt(columns, rows, characters);
    }
}
