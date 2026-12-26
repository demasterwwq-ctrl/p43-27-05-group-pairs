static class WeekPlan
{
    // Условие: README.md, пункт 3.
    public static List<Pair> AllPairs(List<string> names, int days)
    {
        List<Pair> all = new List<Pair>();
        List<string> order = names;
        for (int day = 0; day < days; day++)
        {
            all.AddRange(PairMaker.MakePairs(order));
            order = Rotation.Rotate(order);
        }
        return all;
    }

    // Условие: README.md, пункт 4.
    public static bool HasRepeats(List<Pair> pairs)
    {
        for (int i = 0; i < pairs.Count; i++)
        {
            for (int j = i + 1; j < pairs.Count; j++)
            {
                bool same = pairs[i].First == pairs[j].First && pairs[i].Second == pairs[j].Second;
                bool swapped = pairs[i].First == pairs[j].Second && pairs[i].Second == pairs[j].First;
                if (same || swapped)
                    return true;
            }
        }
        return false;
    }
}
