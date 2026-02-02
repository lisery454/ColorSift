namespace DominantColorExtraction;

public class Octree(List<Rgb> rgbs, int k) : IColorExtract
{
    private readonly List<Rgb> rgbs = rgbs;
    private readonly int k = k;

    private readonly OctreeNode _root = new();

    private readonly List<OctreeNode>[] _levels = [.. Enumerable.Range(0, 8).Select(_ => new List<OctreeNode>())];
    private int _leafCount = 0;

    public List<ColorExtractRecord> Extract()
    {
        // insert all rgb
        foreach (var rgb in rgbs)
        {
            AddColor(_root, rgb, 0);
        }

        // shrink until leaf count <= k
        for (int i = 7; i >= 0 && _leafCount > k; i--)
        {
            var levelNodes = _levels[i];
            foreach (var node in levelNodes.OrderBy(n => n.PixelCount))
            {
                _leafCount -= node.Reduce();
                if (_leafCount <= k) break;
            }
        }

        // collect
        var results = new List<ColorExtractRecord>();
        CollectLeaves(_root, results, rgbs.Count);
        return results.OrderByDescending(x => x.Percentage).ToList();
    }

    private void AddColor(OctreeNode node, Rgb rgb, int level)
    {
        if (level == 8)
        {
            if (node.PixelCount == 0) _leafCount++;
            node.AddPixel(rgb);
            return;
        }

        int index = GetColorIndex(rgb, level);
        if (node.Children[index] == null)
        {
            node.Children[index] = new OctreeNode();
            _levels[level].Add(node.Children[index]);
        }

        AddColor(node.Children[index], rgb, level + 1);
    }

    private int GetColorIndex(Rgb rgb, int level)
    {
        int shift = 7 - level;
        return ((rgb.R >> shift & 1) << 2) | ((rgb.G >> shift & 1) << 1) | (rgb.B >> shift & 1);
    }

    private void CollectLeaves(OctreeNode node, List<ColorExtractRecord> results, int totalPixels)
    {
        if (node.IsLeaf)
        {
            results.Add(new ColorExtractRecord(node.GetAverageColor(), (double)node.PixelCount / totalPixels));
            return;
        }

        foreach (var child in node.Children.Where(c => c != null))
        {
            CollectLeaves(child, results, totalPixels);
        }
    }
    private class OctreeNode
    {
        public long RSum, GSum, BSum;
        public int PixelCount;
        public OctreeNode[] Children = new OctreeNode[8];
        public bool IsLeaf => PixelCount > 0 && Children.All(c => c == null);

        public void AddPixel(Rgb rgb)
        {
            RSum += rgb.R; GSum += rgb.G; BSum += rgb.B;
            PixelCount++;
        }

        public int Reduce()
        {
            int reducedNodes = 0;
            foreach (var child in Children.Where(c => c != null))
            {
                RSum += child.RSum;
                GSum += child.GSum;
                BSum += child.BSum;
                PixelCount += child.PixelCount;
                reducedNodes++;
            }
            Children = new OctreeNode[8];
            return reducedNodes - 1;
        }

        public Rgb GetAverageColor() => new((byte)(RSum / PixelCount), (byte)(GSum / PixelCount), (byte)(BSum / PixelCount));
    }
}