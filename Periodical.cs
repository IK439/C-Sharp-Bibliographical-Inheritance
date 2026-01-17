using System;

namespace BiblioInheritance
{
    class Periodical : Resource
    {
        public string Period
        {
            get; private set;
        }

        // Constructor to create a periodical
        public Periodical(
            string title, 
            string category, 
            string period
        ) : base(title, category)
        {
            Period = period;
        }

        // Updates the status of the periodical
        public override void UpdateStatus()
        {
            Status = "In-use";
        }
    }
}