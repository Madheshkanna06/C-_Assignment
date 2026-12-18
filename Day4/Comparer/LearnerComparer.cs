namespace Day4;
class LearnerComparer : IComparer<Learner>
{
    public int Compare(Learner? x, Learner? y)
    {
        int result = string.Compare(x!.Course, y!.Course);

        if (result != 0)
            return result;

        result = y.Mark.CompareTo(x.Mark);

        if (result != 0)
            return result;

        return string.Compare(x.Name, y.Name);
    }
}