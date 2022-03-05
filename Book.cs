using System.Collections.Generic;

namespace epub2json
{
    class Book
    {
        public Book(string title)
        {
            Title = title;
        }

        public string Title { get; private set; }
        public List<Chapter> Chapters { get; } = new List<Chapter>();
    }
}
