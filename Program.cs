using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using HtmlAgilityPack;

namespace epub2json
{
    class Program
    {
        private static Dictionary<string, string> dico = new Dictionary<string, string>()
        {
            { "week-end-d-enfer-intro.epub", "Week-End d'Enfer - Préambule" },
            { "week-end-d-enfer-reflets-mortels.epub", "Week-End d'Enfer - Reflets mortels" }
        };

        static void Main(string[] args)
        {
            foreach (var epub in Directory.GetDirectories("data"))
            {
                var title = dico[Path.GetFileName(epub)];
                var book = new Book(title);

                var resources = Path.Combine(epub, "OEBPS");
                foreach (var file in Directory.GetFiles(resources))
                {
                    if (file.Contains("_c0"))
                    {
                        var chapter = new Chapter();
                        book.Chapters.Add(chapter);

                        var content = File.ReadAllText(file);

                        var htmlDocument = new HtmlDocument();
                        htmlDocument.OptionFixNestedTags = true;
                        htmlDocument.OptionDefaultStreamEncoding = Encoding.UTF8;
                        htmlDocument.LoadHtml(content);


                        var h1 = htmlDocument.DocumentNode.Descendants("h1").FirstOrDefault()?.InnerText?.Replace("\u00A0", " ");
                        chapter.Title = h1;

                        var sections = htmlDocument.DocumentNode.Descendants("section")
                            .Where(section => section.Attributes["class"].Value.Equals("section1"));
                        foreach (var section in sections)
                        {
                            Paragraph paragraph = new Paragraph();
                            chapter.Paragraphs.Add(paragraph);

                            var h2 = section.Descendants("h2").First().InnerText.Replace("\u00A0", " ");
                            paragraph.Identifier = h2;
                            int identifier;
                            if (!int.TryParse(h2, out identifier))
                            {
                                paragraph.Title = h2;
                            }

                            var p = section.Descendants()
                                .Where(child => child.Name.Equals("p") || child.Name.Equals("li"))
                                .Select(p => p.InnerText.Replace("\u00A0", " "));
                            paragraph.Texts.AddRange(p);

                            var figures = section.Descendants("figure");
                            foreach (var figure in figures)
                            {
                                // Paragraph image = new Paragraph();
                                // chapter.Paragraphs.Add(image);

                                var pfigure = figure.Descendants("p")
                                    .Select(p => p.InnerText.Replace("\u00A0", " "));

                                var img = figure.Descendants("img")
                                    .Select(i => i.Attributes["src"].Value)
                                    .Single();

                                if (!pfigure.Any())
                                {
                                    paragraph.Image = $"/{img}";
                                }
                                else
                                {
                                    var legend = pfigure.Single();

                                    var imageLink = legend.Split(new char[] { ' ', '•' })[0].Trim();
                                    Console.WriteLine(imageLink);
                                    var imageParagraph = chapter.Paragraphs.Single(p => p.Identifier == imageLink);

                                    paragraph.Texts.Remove(legend);
                                    imageParagraph.Legend = legend;
                                    imageParagraph.Image = $"/{img}";
                                }
                            }

                            GetNexts(paragraph, p);
                        }
                    }
                }

                if (title == "Week-End d'Enfer - Préambule")
                {
                    int id = 1;
                    Paragraph current = null;
                    foreach (var chapter in book.Chapters)
                    {
                        foreach (var paragraph in chapter.Paragraphs)
                        {
                            paragraph.Identifier = id.ToString();
                            id++;
                            paragraph.NextParagraphs.Clear();
                            paragraph.NextParagraphs.Add(new Next(id));
                            current = paragraph;
                        }
                    }

                    current.NextParagraphs.Clear();
                }

                List<string> context = new List<string>();
                var allParagraphs = book.Chapters.SelectMany(p => p.Paragraphs);
                BrowseParagraphs(context, allParagraphs.First(), allParagraphs);
                var allIds = allParagraphs.Select(p => p.Identifier).Distinct();
                var browseIds = context.Select(c => c.Split('.')[1]).Distinct();
                var difference = allIds.Except(browseIds);
                foreach (var missing in difference)
                {
                    Console.WriteLine(missing);
                }

                var json = JsonSerializer.Serialize(book, new JsonSerializerOptions()
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    IgnoreNullValues = true
                });

                var pathParts = book.Title.Split(" - ");
                var targetFile = $"{pathParts[1]}.json";
                var targetPath = @"D:\repo\froussland\src\core\books";
                File.WriteAllText(Path.Combine(targetPath, pathParts[0], targetFile), json, Encoding.UTF8);
            }
        }

        private static void BrowseParagraphs(List<string> context, Paragraph paragraph, IEnumerable<Paragraph> allParagraphs)
        {
            foreach (var next in paragraph.NextParagraphs)
            {
                var nextParagraph = allParagraphs.Single(p => p.Identifier == next.Identifier);
                var key = $"{paragraph.Identifier}.{next.Identifier}";
                if (!context.Contains(key))
                {
                    context.Add(key);
                    BrowseParagraphs(context, nextParagraph, allParagraphs);
                }
            }
        }

        private static void GetNexts(Paragraph paragraph, IEnumerable<string> lines)
        {
            var nexts = new List<Next>();

            var allLines = string.Join(' ', lines);

            var parts = allLines.Split(new[] { ' ', '.', ',' });
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Equals("au"))
                {
                    int next = 0;
                    string nextPart = "";
                    try
                    {
                        nextPart = parts[i + 1];
                    }
                    catch
                    {
                        Console.WriteLine(allLines);
                        throw;
                    }

                    if (int.TryParse(nextPart, out next))
                    {
                        var character = parts[i - 3];
                        if (character == "Mimi")
                        {
                            nexts.Add(new Next(next) { Condition = "Mimi Merlin" });
                        }
                        else if (character == "Éric")
                        {
                            nexts.Add(new Next(next) { Condition = "Eric Brian" });
                        }
                        else
                        {
                            nexts.Add(new Next(next));
                        }
                    }
                }

                if (parts[i].Equals("inventaire"))
                {
                    if (paragraph.Identifier == "Comment jouer ?")
                    {
                    }
                    else if (paragraph.Identifier == "20")
                    {
                        paragraph.Item = "Étiquette de la veste";
                    }
                    else if (paragraph.Identifier == "22")
                    {
                        paragraph.Item = "Étiquette de la veste";
                    }
                    else if (paragraph.Identifier == "26")
                    {
                        paragraph.Item = "Lettre codée";
                    }
                    else if (paragraph.Identifier == "30")
                    {
                        paragraph.Item = "Lettre codée";
                    }
                    else if (paragraph.Identifier == "52")
                    {
                        paragraph.Item = "Livre de Lépine";
                    }
                    else if (paragraph.Identifier == "72")
                    {
                        paragraph.Item = "Livre de Lépine";
                    }
                    else if (paragraph.Identifier == "191")
                    {
                        paragraph.Item = "Laissez-passer";
                    }
                    else if (paragraph.Identifier == "206")
                    {
                        paragraph.Item = "Laissez-passer";
                    }
                    else if (paragraph.Identifier == "212")
                    {
                        paragraph.Item = "Brassard trèfle OU Brassard cœur";
                    }
                    else if (paragraph.Identifier == "215")
                    {
                        paragraph.Item = "Épée de l'homme de pique OU Épée de l'homme de cœur OU Épée de l'homme de carreau";
                    }
                    else
                    {
                        Console.WriteLine(paragraph.Identifier);
                        throw new Exception(allLines);
                    }
                }
            }

            string image = null;

            if (allLines.Contains("onsulte l’ordinateur"))
            {
                // TODO Ordinateur
                if (allLines.Contains("p. 49"))
                {
                    image = "images/e9782014613377_i0020.jpg";
                    nexts.AddRange(new[] { "42", "27", "43" }.Select(u => new Next(u)));
                }
                else if (allLines.Contains("p. 99"))
                {
                    image = "images/e9782014613377_i0030.jpg";
                    nexts.AddRange(new[] { "47", "46", "131", "134", "132" }.Select(u => new Next(u)));
                }
                else if (allLines.Contains("p. 96"))
                {
                    // image = "images/e9782014613377_i0003";
                }
                else
                {
                    Console.WriteLine(allLines);
                    throw new Exception();
                }
            }

            else if (allLines.EndsWith(" FIN"))
            {
                // TODO Fin !
            }

            else if (!nexts.Any())
            {
                int id = 0;
                if (int.TryParse(paragraph.Identifier, out id))
                {
                    Console.WriteLine(allLines);
                    throw new Exception();
                }
            }

            if (image != null)
            {
                if (paragraph.Image != null)
                {
                    Console.WriteLine($"Try replace existing image: {paragraph.Image}");
                    throw new Exception();
                }
                paragraph.Image = $"/{image}";
            }


            paragraph.NextParagraphs.AddRange(nexts);
        }
    }

    class Book
    {
        public Book(string title)
        {
            Title = title;
        }

        public string Title { get; private set; }
        public List<Chapter> Chapters { get; } = new List<Chapter>();
    }

    class Chapter
    {
        public string Title { get; set; }
        public List<Paragraph> Paragraphs { get; } = new List<Paragraph>();
    }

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

    class Next
    {
        public Next(string identifier)
        {
            this.Identifier = identifier;
        }

        public Next(int identifier) :
            this(identifier.ToString())
        {
        }

        public string Identifier { get; private set; }
        public string Condition { get; set; }
    }
}
