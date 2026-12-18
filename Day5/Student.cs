namespace Day5;

class Student
{
    public string Name { get; set; }
    public int Score { get; set; }

    public Student(string Name, int Score)
    {
        this.Name = Name;
        this.Score = Score;
    }
}