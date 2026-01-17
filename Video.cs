using System;

namespace BiblioInheritance
{
    class Video : Resource
    {
        public string Director
        {
            get; private set;
        }

        public int RunTime
        {
            get; private set;
        }

        public string MediaType
        {
            get; private set;
        }

        // Constructor to create a video
        public Video(
            string title,
            string director,
            string category,
            int runTime,
            string mediaType
        ) : base(title, category)
        {
            Director = director;
            RunTime = runTime;
            MediaType = mediaType;
        }

        // Displays information about the video
        public override void GetInfo()
        {
            Console.WriteLine("*** Resource Info ***");
            Console.WriteLine(
                $"Title: {Title}\n" +
                $"Category: {Category}\n" +
                $"Status: {Status}\n" +
                $"Director: {Director}\n" +
                $"Run Time: {RunTime}\n" +
                $"Media Type: {MediaType}"
            );
        }
    }
}