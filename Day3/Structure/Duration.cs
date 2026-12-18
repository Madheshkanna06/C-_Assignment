public readonly struct Duration
{
    public int Hours { get; }
    public int Minutes { get; }

    public Duration(int hours, int minutes)
    {
        //Task - 4
        if (hours < 0)
            throw new ArgumentException("Hours cannot be negative");

        if (minutes < 0 || minutes >= 60)
            throw new ArgumentException("Minutes must be between 0 and 59");

        Hours = hours;
        Minutes = minutes;
    }

    public override string ToString()
    {
        return $"{Hours} Hours {Minutes} Minutes";
    }
}