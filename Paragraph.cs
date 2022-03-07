using System.Collections.Generic;

namespace epub2json
{
    class Paragraph
    {
        public string Identifier { get; set; }
        public string Title { get; set; }
        public List<string> AddItems { get; set; }
        public List<string> RemoveItems { get; set; }
        public List<string> ChooseItems { get; set; }
        public string Image { get; set; }
        public string Legend { get; set; }
        public List<string> Texts { get; } = new List<string>();
        public List<Next> NextParagraphs { get; } = new List<Next>();
        public bool? IsDead { get; set; }
    }
}
