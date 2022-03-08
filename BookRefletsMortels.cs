using System;
using System.Collections.Generic;
using System.Linq;

namespace epub2json
{
    class BookRefletsMortels : BookBase
    {
        private const string LettreCodee = "Lettre codée";
        private const string EtiquetteDeLaVeste = "Étiquette de la veste";
        private const string LivreDeLepine = "Livre de Lépine";
        private const string LaissezPasser = "Laissez-passer";
        private const string BrassardTrefle = "Brassard trèfle";
        private const string BrassardCoeur = "Brassard cœur";
        private const string EpeeDeLHommeDePique = "Épée de l'homme de pique";
        private const string EpeeDeLHommeDeCoeur = "Épée de l'homme de cœur";
        private const string EpeeDeLHommeDeCarreau = "Épée de l'homme de carreau";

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
                    new Next("47") { Condition = LettreCodee },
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
                paragraph.ChooseItems = new List<string>() { EtiquetteDeLaVeste };
            }
            else if (new[] {"26", "30"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>() { LettreCodee };
            }
            else if (new[] {"52", "72"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>() { LivreDeLepine };
            }
            else if (new[] {"191", "206"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>() { LaissezPasser };
            }
            else if (new[] {"212"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>()
                {
                    BrassardTrefle,
                    BrassardCoeur
                };
            }
            else if (new[] {"215"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>()
                {
                    EpeeDeLHommeDePique,
                    EpeeDeLHommeDeCoeur,
                    EpeeDeLHommeDeCarreau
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
                    nexts.Add(new Next(next) { Condition = LivreDeLepine });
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
                    nexts.Add(new Next(next) { Condition = EtiquetteDeLaVeste });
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
                    nexts.Add(new Next(next) { Condition = LaissezPasser });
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
                    nexts.Add(new Next(next) { Condition = EpeeDeLHommeDeCarreau });
                }
                else if (next == 210)
                {
                    nexts.Add(new Next(next) { Condition = EpeeDeLHommeDePique });
                }
                else if (next == 216)
                {
                    nexts.Add(new Next(next) { Condition = EpeeDeLHommeDeCoeur });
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
                // add starter kit
                paragraph.AddItems = new List<string>()
                {
                    "Tazer",
                    "Bombe au poivre",
                    "Téléphone portable",
                    "Électropass"
                };

                // remove all
                paragraph.RemoveItems = new List<string>()
                {
                    EtiquetteDeLaVeste,
                    LettreCodee,
                    LivreDeLepine,
                    LaissezPasser,

                    BrassardTrefle,
                    BrassardCoeur,

                    EpeeDeLHommeDePique,
                    EpeeDeLHommeDeCoeur,
                    EpeeDeLHommeDeCarreau
                };
            }
            // else if (allNextIds.All(id => new[] { "47", "80", "88", "178", "203", "209", "225", "227" }.Contains(id)))
            // {
            //     // do not need to remove item
            // }
            // else if (allNextIds.All(id => new[] { "215" }.Contains(id)))
            // {
            //     paragraph.RemoveItems = new List<string>()
            //     {
            //         EpeeDeLHommeDePique,
            //         EpeeDeLHommeDeCoeur,
            //         EpeeDeLHommeDeCarreau
            //     };
            // }
            // else if (allNextIds.All(id => new[] { "1" }.Contains(id)))
            // {
            //     paragraph.RemoveItems = new List<string>()
            //     {
            //         EtiquetteDeLaVeste,
            //         LettreCodee,
            //         LivreDeLepine
            //     };
            // }
            // else if (allNextIds.All(id => new[] { "27" }.Contains(id)))
            // {
            //     paragraph.RemoveItems = new List<string>()
            //     {
            //         EtiquetteDeLaVeste,
            //         LettreCodee,
            //         LivreDeLepine,
            //         LaissezPasser,
            //     };
            // }
            // else
            // {
            //     base.UseRemoveItems(book, chapter, paragraph, allNextIds);
            // }
        }

        public override void HandleHiddenNext(Paragraph paragraph, List<Next> nexts)
        {
        }
    }
}
