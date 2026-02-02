using DominantColorExtraction;

public interface IColorExtract
{
    List<ColorExtractRecord> Extract();
}

public record ColorExtractRecord(Rgb Color, double Percentage);

public static class ColorExtractResultExtension
{
    public static void Print(this List<ColorExtractRecord> result)
    {
        Console.WriteLine($"--- dominant {result.Count} colors:  ---");
        for (var i = 0; i < result.Count; i++)
        {
            var color = result[i].Color;
            var percentage = result[i].Percentage * 100;
            string colorBlock = $"\u001b[48;2;{color.R};{color.G};{color.B}m      \u001b[0m";

            string hex = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
            string rgb = $"rgb({color.R}, {color.G}, {color.B})";

            Console.WriteLine($"{colorBlock}  {hex,-12} {rgb,-20} {percentage,5:F3}%");
        }
        Console.WriteLine();
    }
}