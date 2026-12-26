static class PairMaker
{
    // Условие: README.md, пункт 1.
    public static List<Pair> MakePairs(List<string> names)
    {
        List<Pair> pairs = new List<Pair>();
        for (int i = 0; i < names.Count / 2; i++)
            pairs.Add(new Pair(names[i], names[names.Count - 1 - i]));
        return pairs;
    }
}
