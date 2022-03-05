using System.Collections.Generic;

namespace epub2json
{
    class Paragraph
    {
        public string Identifier { get; set; }
        public string Title { get; set; }
        public string Item { get; set; }
        public string Image { get; set; }
        public string Legend { get; internal set; }
        public List<string> Texts { get; } = new List<string>();
        public List<Next> NextParagraphs { get; } = new List<Next>();
    }
}
