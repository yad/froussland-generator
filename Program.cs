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
        // Fix va 187
        // Feat possèdes
        // http://localhost:3000/Week-End%20d'Enfer/Reflets%20mortels/Mimi%20Merlin?id=197
        // Lettre codée
        // http://localhost:3000/Week-End%20d'Enfer/Reflets%20mortels/Mimi%20Merlin?id=30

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
                                    Console.WriteLine("ImageLink {0}", imageLink);
                                    var imageParagraph = chapter.Paragraphs.Single(p => p.Identifier == imageLink);

                                    paragraph.Texts.Remove(legend);
                                    imageParagraph.Legend = legend;
                                    imageParagraph.Image = $"/{img}";
                                }
                            }

                            if (title != "Week-End d'Enfer - Préambule")
                            {
                                GetNexts(paragraph, p);
                            }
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
                            paragraph.NextParagraphs.Add(new Next(id));
                            current = paragraph;
                        }
                    }
                    current.NextParagraphs.Clear();
                }
                else
                {
                    List<string> edges = new List<string>();
                    List<string> loops = new List<string>();
                    var allParagraphs = book.Chapters.SelectMany(p => p.Paragraphs);
                    BrowseParagraphs(edges, loops, allParagraphs.First(), allParagraphs);
                    var allIds = allParagraphs.Select(p => p.Identifier).Distinct();
                    var browseIds = edges.Select(c => c.Split('.')[1]).Distinct();
                    var difference = allIds.Except(browseIds);
                    foreach (var orphan in difference)
                    {
                        Console.WriteLine("Orphan {0}", orphan);
                    }
                    foreach (var loop in loops.OrderBy(u => int.Parse(u)))
                    {
                        // Console.WriteLine("Loop {0}", loop);
                    }
                    var solve = new List<string>();
                    var current = allParagraphs.Last().Identifier;
                    do
                    {
                        var to = edges.FirstOrDefault(edge => edge.Contains("." + current));
                        solve.Insert(0, current);
                        current = to.Split(".")[0];
                    } while(current != "1");
                    solve.Insert(0, current);
                    Console.WriteLine("Solve {0}", string.Join('>', solve));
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

        private static void BrowseParagraphs(List<string> edges, List<string> loops, Paragraph paragraph, IEnumerable<Paragraph> allParagraphs)
        {
            var from = edges.Select(c => c.Split(".")[0]);
            var allBrowsed = paragraph.NextParagraphs.All(p => from.Contains(p.Identifier));
            if (allBrowsed)
            {
                if (paragraph.NextParagraphs.Count == 1 && paragraph.NextParagraphs[0].Identifier == "1")
                {
                    // skip restart
                }
                else if (!loops.Contains(paragraph.Identifier))
                {
                    loops.Add(paragraph.Identifier);
                }
            }
            foreach (var next in paragraph.NextParagraphs)
            {
                var nextParagraph = allParagraphs.Single(p => p.Identifier == next.Identifier);
                var key = $"{paragraph.Identifier}.{next.Identifier}";
                if (!edges.Contains(key))
                {
                    edges.Add(key);
                    BrowseParagraphs(edges, loops, nextParagraph, allParagraphs);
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
                            if (allLines.Contains("possèdes"))
                            {
                                if (paragraph.Identifier == "55")
                                {
                                    if (next == 64)
                                    {
                                        nexts.Add(new Next(next) { Condition = "Livre de Lépine" });
                                    }
                                    else
                                    {
                                        nexts.Add(new Next(next));
                                    }
                                }
                                else if (paragraph.Identifier == "187")
                                {
                                    if (next == 202)
                                    {
                                        nexts.Add(new Next(next) { Condition = "Étiquette de la veste" });
                                    }
                                    else
                                    {
                                        nexts.Add(new Next(next));
                                    }
                                }
                                else if (paragraph.Identifier == "197")
                                {
                                    if (next == 198)
                                    {
                                        nexts.Add(new Next(next) { Condition = "Laissez-passer" });
                                    }
                                    else
                                    {
                                        nexts.Add(new Next(next));
                                    }
                                }
                                else if (paragraph.Identifier == "226")
                                {
                                    if (next == 231)
                                    {
                                        nexts.Add(new Next(next) { Condition = "Épée de l'homme de carreau" });
                                    }
                                    else if (next == 210)
                                    {
                                        nexts.Add(new Next(next) { Condition = "Épée de l'homme de pique" });
                                    }
                                    else if (next == 216)
                                    {
                                        nexts.Add(new Next(next) { Condition = "Épée de l'homme de cœur" });
                                    }
                                    else
                                    {
                                        nexts.Add(new Next(next));
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Owns ({0}) : {1}", paragraph.Identifier, allLines);
                                }
                            }
                            else
                            {
                                nexts.Add(new Next(next));
                            }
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
                        Console.WriteLine("Inventaire {0}", paragraph.Identifier);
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
                    nexts.InsertRange(0, new[]
                    {
                        new Next("42") { Condition = "Mimi Merlin" },
                        new Next("27"),
                        new Next("43")  { Condition = "Eric Brian" }
                    });
                }
                else if (allLines.Contains("p. 99"))
                {
                    image = "images/e9782014613377_i0030.jpg";
                    nexts.InsertRange(0, new[]
                    {
                        new Next("47") { Condition = "Lettre codée" },
                        new Next("46"),
                        new Next("131"),
                        new Next("134"),
                        new Next("132")
                    });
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
}
