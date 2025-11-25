using System;

class Program
{
    static void Main(string[] args)
    {
        Printer printer = new Printer();

        printer.Print("Hello World");
        printer.Print(2025);
        printer.Print("Hello Again", 3);
    }
}
