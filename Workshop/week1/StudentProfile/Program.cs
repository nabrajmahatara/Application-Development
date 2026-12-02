using System;
namespace StudentProfile

{
    class Program
    {
        static void Main(string[] args)
        {
            string fullname = "Nabraj Mahatara";
            int age = 20;
            string collegename = "ICP";
            string course = "Application Development";
            String semester = "5th";
            string email = "nabrajmahatara0@gmail.com";
            long phonenumber = 9826105492;

            string favourite_programming_language = "c#";
            string favourite_technology = ".NET";
            string motivational_quote = "Whatever happens happerns for a reason";


            Console.WriteLine("----------------------------");
            Console.WriteLine("      Student Profile       ");
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Full Name :  {fullname}");
            Console.WriteLine($"Age :  {age}");
            Console.WriteLine($"College Name :  {collegename}");
            Console.WriteLine($"Course :  {course}");
            Console.WriteLine($"Semester :  {semester}");
            Console.WriteLine($"Email :  {email}");
            Console.WriteLine($"Phone Number :  {phonenumber}");
            Console.WriteLine($"Favourite Programming Language :  {favourite_programming_language}");
            Console.WriteLine($"Favourite Technology :  {favourite_technology}");
            Console.WriteLine($"Motivational Quote :  {motivational_quote}");

        }
    }
}