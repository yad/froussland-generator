using System.Collections.Generic;

namespace epub2json
{
    class Chapter
    {
        public int Identifier { get; set; }
        public string Title { get; set; }
        public List<Paragraph> Paragraphs { get; } = new List<Paragraph>();
    }
}
