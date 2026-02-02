using SkiaSharp;

namespace DominantColorExtraction;

public record Rgb(byte R, byte G, byte B)
{
    public double DistanceSquared(Rgb other)
    {
        return Math.Pow(R - other.R, 2) + Math.Pow(G - other.G, 2) + Math.Pow(B - other.B, 2);
    }
}

public static class FileInfoExtension
{
    public static List<Rgb> ToRgbList(this FileInfo fileInfo)
    {
        string imagePath = fileInfo.FullName;

        using var bitmap = SKBitmap.Decode(imagePath);
        if (bitmap == null) throw new Exception("read file to bitmap fail.");

        var info = new SKImageInfo(100, 100);
        using var resized = bitmap.Resize(info, SKSamplingOptions.Default);

        var pixels = resized.Pixels.Select(p => new Rgb(p.Red, p.Green, p.Blue)).ToList();
        return pixels;
    }
}
