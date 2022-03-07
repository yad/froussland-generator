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
            { "week-end-d-enfer-reflets-mortels.epub", "Week-End d'Enfer - Reflets mortels" },
            { "week-end-d-enfer-le-cauchemar-de-mme-henry.epub", "Week-End d'Enfer - Le Cauchemar de Mme Henry" }
        };

        private static Dictionary<string, BookBase> bookTypes = new Dictionary<string, BookBase>()
        {
            { "Week-End d'Enfer - Préambule", null },
            { "Week-End d'Enfer - Reflets mortels", new BookRefletsMortels() },
            { "Week-End d'Enfer - Le Cauchemar de Mme Henry", new BookLeCauchemarDeMmeHenry() }
        };

        static void Main(string[] args)
        {
            foreach (var epub in Directory.GetDirectories("data"))
            {
                var title = dico[Path.GetFileName(epub)];
                var book = new Book(title);
                var helper = bookTypes[title];

                Console.WriteLine("========== {0} ==========", title);

                var resources = Path.Combine(epub, "OEBPS");
                foreach (var file in Directory.GetFiles(resources))
                {
                    if (file.Contains("_c0"))
                    {
                        var chapter = new Chapter();
                        chapter.Identifier = book.Chapters.Count + 1;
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
                                .Select(p => p.InnerText.Replace("\u00A0", " ").Replace("\n", " ").Replace("  ", " ").Replace("  ", " ").Replace("  ", " ").Replace("  ", " ").Replace("  ", " "));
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

                                    var imageLink = legend.Split(new char[] { ' ', '•', '.' })[0].Trim();
                                    // Console.WriteLine("ImageLink {0}", imageLink);
                                    var imageParagraph = chapter.Paragraphs.Single(p => p.Identifier == imageLink);

                                    paragraph.Texts.Remove(legend);
                                    imageParagraph.Legend = legend;
                                    imageParagraph.Image = $"/{img}";
                                }
                            }

                            if (helper != null)
                            {
                                EnhanceParagraph(helper, paragraph, p);
                            }
                        }
                    }
                }

                if (helper == null)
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
                    foreach (var orphan in difference.Where(id => id != "1"))
                    {
                        Console.WriteLine("Orphan ({0})", orphan);
                    }
                    foreach (var loop in loops.OrderBy(u => int.Parse(u)))
                    {
                        // Console.WriteLine("Loop ({0})", loop);
                    }

                    var last = allParagraphs.Last().Identifier;
                    var mimi = allParagraphs.SelectMany(p => p.NextParagraphs)
                        .Where(p => p.Condition != "Eric Brian").Select(p => p.Identifier).Distinct().ToList();
                    Console.WriteLine("[Mimi Merlin solution]:");
                    FindWay(edges, mimi, "1", "1", last);
                    var eric = allParagraphs.SelectMany(p => p.NextParagraphs)
                        .Where(p => p.Condition != "Mimi Merlin").Select(p => p.Identifier).Distinct().ToList();
                    Console.WriteLine("[Eric Brian solution]:");
                    FindWay(edges, eric, "1", "1", last);

                    foreach (var chapter in book.Chapters)
                    {
                        var firstParagraph = chapter.Paragraphs.First();
                        var firstParagraphId = firstParagraph.Identifier;
                        helper.UseRemoveItems(book, chapter, firstParagraph, new List<string>());
                        // Console.WriteLine("Chapters {0}: {1}", chapter.Identifier, firstParagraph);

                        foreach (var paragraph in chapter.Paragraphs)
                        {
                            var allNextIds = paragraph.NextParagraphs.Select(n => n.Identifier).ToList();
                            if (paragraph.IsDead.HasValue && paragraph.IsDead.Value)
                            {
                                if (!allNextIds.Contains(firstParagraphId))
                                {
                                    helper.UseRemoveItems(book, chapter, paragraph, allNextIds);
                                }
                                else
                                {
                                    var removeItems = chapter.Paragraphs.Where(p => p.ChooseItems != null).SelectMany(p => p.ChooseItems).Distinct().ToList();
                                    if (removeItems.Any())
                                    {
                                        paragraph.RemoveItems = removeItems;
                                    }
                                }
                            }
                        }
                    }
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

        private static bool FindWay(List<string> edges, List<string> keep, string previous, string next, string last)
        {
            foreach (var edge in edges.Where(e => e.StartsWith($"{next}.")))
            {
                string to = edge.Split('.')[1];
                if (to == last)
                {
                    Console.WriteLine($"{previous}.{last}");
                    return true;
                }
                else if (!keep.Contains(to))
                {
                    // skip
                }
                else if (previous.Split('.').Contains(to))
                {
                    // already browse ignore
                }
                else
                {
                    var newPrevious = $"{previous}.{to}";
                    if (FindWay(edges, keep, newPrevious, to, last))
                    {
                        return true;
                    }
                }
            }

            return false;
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
                var nextParagraph = allParagraphs.SingleOrDefault(p => p.Identifier == next.Identifier);
                if (nextParagraph == null)
                {
                    throw new Exception(next.Identifier);
                }
                var key = $"{paragraph.Identifier}.{next.Identifier}";
                if (!edges.Contains(key))
                {
                    edges.Add(key);
                    BrowseParagraphs(edges, loops, nextParagraph, allParagraphs);
                }
            }
        }

        private static void EnhanceParagraph(BookBase helper, Paragraph paragraph, IEnumerable<string> lines)
        {
            var nexts = new List<Next>();

            var allLines = string.Join(' ', lines);

            var parts = allLines.ToLower().Split(new[] { ' ', '.', ',' });
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Equals("au") || parts[i].Equals("va"))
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
                        if (character == "mimi")
                        {
                            nexts.Add(new Next(next) { Condition = "Mimi Merlin" });
                        }
                        else if (character == "éric")
                        {
                            nexts.Add(new Next(next) { Condition = "Eric Brian" });
                        }
                        else
                        {
                            if (allLines.Contains("possèdes"))
                            {
                                helper.HandleOwns(paragraph, next, nexts, allLines);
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
                    helper.HandleInventory(paragraph, allLines);
                }

                if (parts[i].Equals("recommence") || parts[i].Equals("reprends"))
                {
                    helper.HandleDead(paragraph, allLines);
                }
            }

            helper.HandleHiddenNext(paragraph, nexts);

            string image = null;

            if (allLines.ToLower().Contains("consulte l’ordinateur"))
            {
                helper.HandleComputer(allLines, ref image, nexts);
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
