using System;

namespace BiblioInheritance
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create a generic resource
            Resource r = new Resource("Mission Impossible", "Action");

            // Display resource info
            r.GetInfo();

            // Update resource status
            r.UpdateStatus();

            // Show updated status
            Console.WriteLine("\n*** Status Update ***");
            Console.WriteLine(r.Status);
            Console.WriteLine();

            // Create a book
            Book b = new Book(
                "Harry Potter and the Prisoner of Azkaban",
                "Fantasy",
                new string[] { "J.K. Rowling" },
                435
            );

            // Display book info
            b.GetInfo();
            Console.WriteLine();

            // Create a periodical
            Periodical p = new Periodical("National Geographic", "Nature", "Monthly");

            // Display periodical info
            p.GetInfo();

            // Update periodical status
            p.UpdateStatus();

            // Show updated status
            Console.WriteLine("\n*** Status Update ***");
            Console.WriteLine(p.Status);
            Console.WriteLine();

            // Create a video
            Video v = new Video(
                "The Avengers",
                "Joss Whedon",
                "Sci-Fi",
                143,
                "Blu-ray"
            );

            // Display video info
            v.GetInfo();
        }
    }
}