using System;
using System.Collections.Generic;
using System.Linq;

namespace epub2json
{
    class BookRefletsMortels : BookBase
    {
        public override void UseComputer(string allLines, ref string image, List<Next> nexts)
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
                base.UseComputer(allLines, ref image, nexts);
            }
        }

        public override void UseInventory(Paragraph paragraph, string allLines)
        {
            if (new[] {"20", "22"}.Contains(paragraph.Identifier))
            {
                paragraph.Item = "Étiquette de la veste";
            }
            else if (new[] {"26", "30"}.Contains(paragraph.Identifier))
            {
                paragraph.Item = "Lettre codée";
            }
            else if (new[] {"52", "72"}.Contains(paragraph.Identifier))
            {
                paragraph.Item = "Livre de Lépine";
            }
            else if (new[] {"191", "206"}.Contains(paragraph.Identifier))
            {
                paragraph.Item = "Laissez-passer";
            }
            else if (new[] {"212"}.Contains(paragraph.Identifier))
            {
                paragraph.Item = "Brassard trèfle OU Brassard cœur";
            }
            else if (new[] {"215"}.Contains(paragraph.Identifier))
            {
                paragraph.Item = "Épée de l'homme de pique OU Épée de l'homme de cœur OU Épée de l'homme de carreau";
            }
            else
            {
                base.UseInventory(paragraph, allLines);
            }
        }

        public override void UseOwns(Paragraph paragraph, int next, List<Next> nexts, string allLines)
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
                base.UseOwns(paragraph, next, nexts, allLines);
            }
        }
    }
}
