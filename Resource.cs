using System;

namespace BiblioInheritance
{
    class Resource
    {
        public string Title
        { get; private set; }

        public string Category
        { get; private set; }

        public string Status
        { get; protected set; }

        // Constructor to create a new resource
        public Resource(string title, string category)
        {
            Title = title;
            Category = category;
            Status = "Available"; // Default status
        }

        // Updates the resource status
        public virtual void UpdateStatus()
        {
            Status = "Out";
        }

        // Displays information about the resource
        public virtual void GetInfo()
        {
            Console.WriteLine("*** Resource Info ***");
            Console.WriteLine($"Title: {Title}\nCategory: {Category}\nStatus: {Status}");
        }
    }
}