using System.Collections.Generic;

namespace epub2json
{
    class Chapter
    {
        public string Title { get; set; }
        public List<Paragraph> Paragraphs { get; } = new List<Paragraph>();
    }
}
