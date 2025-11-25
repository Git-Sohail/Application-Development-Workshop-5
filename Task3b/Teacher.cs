using System;

public class Teacher
{
    public string Name { get; set; }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // This method cannot be overridden (no 'virtual' keyword)
    public void SalaryInfo()
    {
        Console.WriteLine("Salary information: Confidential");
    }
}

public class NepaliTeacher : Teacher
{
    public override void Teaching()
    {
        Console.WriteLine("Teacher teaches in Nepali");
    }
}

public class EnglishTeacher : Teacher
{
    // No override needed – uses base class Teaching()
}
