static class Rotation
{
    // Условие: README.md, пункт 2.
    public static List<string> Rotate(List<string> names)
    {
        List<string> result = new List<string>(names);
        if (result.Count < 3)
            return result;

        string last = result[result.Count - 1];
        result.RemoveAt(result.Count - 1);
        result.Insert(1, last);
        return result;
    }
}
