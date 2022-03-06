using System;
using System.Collections.Generic;
using System.Linq;

namespace epub2json
{
    class BookRefletsMortels : BookBase
    {
        public override void HandleComputer(string allLines, ref string image, List<Next> nexts)
        {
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
            else
            {
                base.HandleComputer(allLines, ref image, nexts);
            }
        }

        public override void HandleInventory(Paragraph paragraph, string allLines)
        {
            if (new[] {"20", "22"}.Contains(paragraph.Identifier))
            {
                paragraph.Items = new List<string>() { "Étiquette de la veste" };
            }
            else if (new[] {"26", "30"}.Contains(paragraph.Identifier))
            {
                paragraph.Items = new List<string>() { "Lettre codée" };
            }
            else if (new[] {"52", "72"}.Contains(paragraph.Identifier))
            {
                paragraph.Items = new List<string>() { "Livre de Lépine" };
            }
            else if (new[] {"191", "206"}.Contains(paragraph.Identifier))
            {
                paragraph.Items = new List<string>() { "Laissez-passer" };
            }
            else if (new[] {"212"}.Contains(paragraph.Identifier))
            {
                paragraph.Items = new List<string>()
                {
                    "Brassard trèfle",
                    "Brassard cœur"
                };
            }
            else if (new[] {"215"}.Contains(paragraph.Identifier))
            {
                paragraph.Items = new List<string>()
                {
                    "Épée de l'homme de pique",
                    "Épée de l'homme de cœur",
                    "Épée de l'homme de carreau"
                };
            }
            else
            {
                base.HandleInventory(paragraph, allLines);
            }
        }

        public override void HandleOwns(Paragraph paragraph, int next, List<Next> nexts, string allLines)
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
                base.HandleOwns(paragraph, next, nexts, allLines);
            }
        }

        public override void HandleDead(Paragraph paragraph, string allLines)
        {
            if (new[] {
                "5", "13", "42", "43", "84", "94", "102", "103",
                "111", "121", "127", "129", "130", "133", "163",
                "179", "183", "186", "190", "196", "201", "205",
                "211", "218", "220", "221", "222"
                }.Contains(paragraph.Identifier))
            {
                paragraph.IsDead = true;
            }
            else if (new[] { "215" }.Contains(paragraph.Identifier))
            {
                // ignore
            }
            else
            {
                base.HandleDead(paragraph, allLines);
            }
        }

        public override void UseRemoveItems(Book book, Chapter chapter, Paragraph paragraph, List<string> allNextIds)
        {
            if (paragraph.Identifier == "1")
            {
                // remove all
                paragraph.RemoveItems = new List<string>()
                {
                    "Étiquette de la veste",
                    "Lettre codée",
                    "Livre de Lépine",
                    "Laissez-passer",

                    "Brassard trèfle",
                    "Brassard cœur",

                    "Épée de l'homme de pique",
                    "Épée de l'homme de cœur",
                    "Épée de l'homme de carreau"
                };
            }
            else if (allNextIds.All(id => new[] { "47", "80", "88", "178", "203", "209", "225", "227" }.Contains(id)))
            {
                // do not need to remove item
            }
            else if (allNextIds.All(id => new[] { "215" }.Contains(id)))
            {
                paragraph.RemoveItems = new List<string>()
                {
                    "Épée de l'homme de pique",
                    "Épée de l'homme de cœur",
                    "Épée de l'homme de carreau"
                };
            }
            else if (allNextIds.All(id => new[] { "1" }.Contains(id)))
            {
                paragraph.RemoveItems = new List<string>()
                {
                    "Étiquette de la veste",
                    "Lettre codée",
                    "Livre de Lépine"
                };
            }
            else if (allNextIds.All(id => new[] { "27" }.Contains(id)))
            {
                paragraph.RemoveItems = new List<string>()
                {
                    "Étiquette de la veste",
                    "Lettre codée",
                    "Livre de Lépine",
                    "Laissez-passer",
                };
            }
            else
            {
                base.UseRemoveItems(book, chapter, paragraph, allNextIds);
            }
        }
    }
}
