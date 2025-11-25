using System;

class Program
{
    static void Main(string[] args)
    {
        // Nepali Teacher object
        NepaliTeacher nt = new NepaliTeacher();
        nt.Name = "Ram";
        Console.WriteLine("Nepali Teacher: " + nt.Name);
        nt.Teaching();
        nt.SalaryInfo();

        Console.WriteLine();

        // English Teacher object
        EnglishTeacher et = new EnglishTeacher();
        et.Name = "John";
        Console.WriteLine("English Teacher: " + et.Name);
        et.Teaching();     // uses base class version
        et.SalaryInfo();   // cannot be overridden
    }
}
