class Patient
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }

    public Patient(string name, int age)
    {
        Name = name;
        Age = age;
        Gender = "Not Specified";
    }
    public Patient(string name, int age, string gender)
    {
        Name = name;
        Age = age;
        Gender = gender;
    }
}