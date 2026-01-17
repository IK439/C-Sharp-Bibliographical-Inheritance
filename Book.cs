using System;

namespace BiblioInheritance
{
    class Book : Resource
    {
        public string[] Authors
        { 
            get; private set; 
        }

        public int PageCount
        { 
            get; private set; 
        }

        // Constructor to create a book
        public Book(
            string title,
            string category,
            string[] authors,
            int pageCount
        ) : base(title, category)
        {
            // If authors array is null, initialize to empty array
            Authors = authors ?? Array.Empty<string>();
            PageCount = pageCount;
        }

        // Returns list of authors
        public string[] GetAuthors()
        {
            return Authors;
        }
    }
}