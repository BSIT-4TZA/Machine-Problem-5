using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your name here: ");
        string name = Console.ReadLine()!;
        Console.Write("Enter your email here: ");
        string email = Console.ReadLine()!;
        Console.Write("Enter your course here: ");
        string course = Console.ReadLine()!;
        Console.Write("Enter your favourite subject here: ");
        string favouritesubject = Console.ReadLine()!;
        {
            Console.WriteLine("REGISTRATION SUMMARY");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Email: " + email);
            Console.WriteLine("Course: " + course);
            Console.WriteLine("Favourite Subject: " + favouritesubject);
        }
    }

}