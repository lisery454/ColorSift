namespace DominantColorExtraction;

public class KMeans(List<Rgb> rgbs, int k) : IColorExtract
{
    private readonly List<Rgb> rgbs = rgbs;
    private readonly int k = k;

    public List<ColorExtractRecord> Extract()
    {
        var totalPixels = rgbs.Count;
        var random = new Random();

        var colors = rgbs.OrderBy(_ => random.Next()).Take(k).ToList();
        var counts = Enumerable.Range(0, k).Select(_ => 0).ToList();

        for (int iter = 0; iter < 10; iter++)
        {
            var clusters = Enumerable.Range(0, k).Select(_ => new List<Rgb>()).ToList();

            foreach (var p in rgbs)
            {
                int bestIndex = 0;
                double minDist = double.MaxValue;
                for (int i = 0; i < k; i++)
                {
                    double dist = p.DistanceSquared(colors[i]);
                    if (dist < minDist) { minDist = dist; bestIndex = i; }
                }
                clusters[bestIndex].Add(p);
            }

            for (int i = 0; i < k; i++)
            {
                if (clusters[i].Count > 0)
                {
                    var avgR = (byte)clusters[i].Average(p => p.R);
                    var avgG = (byte)clusters[i].Average(p => p.G);
                    var avgB = (byte)clusters[i].Average(p => p.B);
                    colors[i] = new Rgb(avgR, avgG, avgB);
                    if (iter == 9) counts[i] = clusters[i].Count;
                }
            }
        }

        return [.. colors
            .Select((c, index) => new ColorExtractRecord(c, (double)counts[index] / totalPixels))
            .OrderByDescending(x => x.Percentage)];
    }
}