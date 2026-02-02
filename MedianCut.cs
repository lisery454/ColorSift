namespace DominantColorExtraction;

public class MedianCut(List<Rgb> rgbs, int k) : IColorExtract
{
    private readonly List<Rgb> rgbs = rgbs;
    private readonly int k = k;

    public List<ColorExtractRecord> Extract()
    {
        var totalPixels = rgbs.Count;

        var buckets = new List<List<Rgb>> { rgbs };
        while (buckets.Count < k)
        {
            var widestBucket = buckets
                .Where(b => b.Count >= 2)
                .OrderByDescending(b => GetMaxRange(b))
                .FirstOrDefault();

            if (widestBucket == null) break;

            var channel = GetWidestChannel(widestBucket);
            var sorted = SortByChannel(widestBucket, channel);

            int median = sorted.Count / 2;
            var part1 = sorted.GetRange(0, median);
            var part2 = sorted.GetRange(median, sorted.Count - median);

            buckets.Remove(widestBucket);
            buckets.Add(part1);
            buckets.Add(part2);
        }

        var colors = buckets.Select(b => new ColorExtractRecord(new Rgb(
            (byte)b.Average(p => p.R),
            (byte)b.Average(p => p.G),
            (byte)b.Average(p => p.B)
        ), (double)b.Count / totalPixels)).ToList();

        return colors;


    }

    private static int GetMaxRange(List<Rgb> bucket)
    {
        int rRange = bucket.Max(p => p.R) - bucket.Min(p => p.R);
        int gRange = bucket.Max(p => p.G) - bucket.Min(p => p.G);
        int bRange = bucket.Max(p => p.B) - bucket.Min(p => p.B);
        return Math.Max(rRange, Math.Max(gRange, bRange));
    }

    private static string GetWidestChannel(List<Rgb> bucket)
    {
        int rRange = bucket.Max(p => p.R) - bucket.Min(p => p.R);
        int gRange = bucket.Max(p => p.G) - bucket.Min(p => p.G);
        int bRange = bucket.Max(p => p.B) - bucket.Min(p => p.B);

        if (rRange >= gRange && rRange >= bRange) return "R";
        if (gRange >= rRange && gRange >= bRange) return "G";
        return "B";
    }

    private static List<Rgb> SortByChannel(List<Rgb> bucket, string channel)
    {
        return channel switch
        {
            "R" => [.. bucket.OrderBy(p => p.R)],
            "G" => [.. bucket.OrderBy(p => p.G)],
            _ => [.. bucket.OrderBy(p => p.B)]
        };
    }
}