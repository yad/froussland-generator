using System.Collections.Generic;
using System.Linq;

namespace epub2json
{
    internal class BookLeCauchemarDeMmeHenry : BookBase
    {
        private const string EchantillonDeLaPatisserie = "Échantillon de la pâtisserie";
        private const string EchantillonDuHangar = "Échantillon du hangar";
        private const string Bocal = "Bocal";
        private const string TubeAEssai = "Tube à essai";
        private const string TrousseauDeClefs = "Trousseau de clefs";
        private const string LettreDuBureau = "Lettre du bureau";
        private const string BoiteAOutils = "Boîte à outils";
        private const string BlanquetteDeVeau = "Blanquette de veau";
        private const string CrochetDeFer = "Crochet de fer";
        private const string BombeAuPoivre = "Bombe au poivre";

        public override void HandleComputer(string allLines, ref string image, List<Next> nexts)
        {
            if (allLines.Contains("p. 45"))
            {
                image = "images/e9782014613360_i0018.jpg";
                nexts.InsertRange(0, new[]
                {
                    new Next("47"),
                    new Next("31"),
                    new Next("16"),
                    new Next("25"),
                });
            }
            else if (allLines.Contains("p. 63"))
            {
                image = "images/e9782014613360_i0025.jpg";
                nexts.InsertRange(0, new[]
                {
                    new Next("51"),
                    new Next("62"),
                    new Next("57"),
                    new Next("72"),
                });
            }
            else if (allLines.Contains("p. 111"))
            {
                image = "images/e9782014613360_i0032.jpg";
                nexts.InsertRange(0, new[]
                {
                    new Next("138"),
                    new Next("131"),
                    new Next("156"),
                });
            }
            else if (allLines.Contains("p. 135"))
            {
                image = "images/e9782014613360_i0039.jpg";
                nexts.InsertRange(0, new[]
                {
                    new Next("193"),
                    new Next("208"),
                    new Next("202"),
                });
            }
            else
            {
                base.HandleComputer(allLines, ref image, nexts);
            }
        }

        public override void HandleInventory(Paragraph paragraph, string allLines)
        {
            if (new[] {"40", "46"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>() { EchantillonDeLaPatisserie };
            }
            else if (new[] {"43"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>() { EchantillonDuHangar };
            }
            else if (new[] {"71"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>() { Bocal };
            }
            else if (new[] {"76"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>() { TubeAEssai };
            }
            else if (new[] {"121"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>() { TrousseauDeClefs };
            }
            else if (new[] {"135"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>() { LettreDuBureau };
            }
            else if (new[] {"144", "146"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>() { BoiteAOutils };
            }
            else if (new[] {"152"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>() { BlanquetteDeVeau };
            }
            else if (new[] {"159"}.Contains(paragraph.Identifier))
            {
                paragraph.ChooseItems = new List<string>() { CrochetDeFer };
            }
            else if (new[] {"224"}.Contains(paragraph.Identifier))
            {
                paragraph.RemoveItems = new List<string>() { BombeAuPoivre };
            }
            else
            {
                base.HandleInventory(paragraph, allLines);
            }
        }

        public override void HandleOwns(Paragraph paragraph, int next, List<Next> nexts, string allLines)
        {
            if (paragraph.Identifier == "21")
            {
                if (next == 7)
                {
                    nexts.Add(new Next(next) { Condition = EchantillonDuHangar });
                }
                else
                {
                    nexts.Add(new Next(next));
                }
            }
            else if (paragraph.Identifier == "28")
            {
                if (next == 14)
                {
                    nexts.Add(new Next(next) { Condition = EchantillonDuHangar });
                }
                else
                {
                    nexts.Add(new Next(next));
                }
            }
            else if (paragraph.Identifier == "33")
            {
                if (next == 45)
                {
                    nexts.Add(new Next(next) { Condition = EchantillonDeLaPatisserie });
                }
                else
                {
                    nexts.Add(new Next(next));
                }
            }
            else if (paragraph.Identifier == "39")
            {
                if (next == 6)
                {
                    nexts.Add(new Next(next) { Condition = EchantillonDeLaPatisserie });
                }
                else
                {
                    nexts.Add(new Next(next));
                }
            }
            else if (paragraph.Identifier == "50")
            {
                if (next == 56)
                {
                    nexts.Add(new Next(next) { Condition = Bocal });
                }
                else
                {
                    nexts.Add(new Next(next));
                }
            }
            else if (paragraph.Identifier == "71")
            {
                if (next == 49)
                {
                    nexts.Add(new Next(next) { Condition = TubeAEssai });
                }
                else
                {
                    nexts.Add(new Next(next));
                }
            }
            else if (paragraph.Identifier == "76")
            {
                if (next == 55)
                {
                    nexts.Add(new Next(next) { Condition = Bocal });
                }
                else
                {
                    nexts.Add(new Next(next));
                }
            }
            else if (paragraph.Identifier == "128")
            {
                if (next == 153)
                {
                    nexts.Add(new Next(next) { Condition = BoiteAOutils });
                }
                else
                {
                    nexts.Add(new Next(next));
                }
            }
            else if (paragraph.Identifier == "138")
            {
                if (next == 143)
                {
                    nexts.Add(new Next(next) { Condition = CrochetDeFer });
                }
                else
                {
                    nexts.Add(new Next(next));
                }
            }
            else if (paragraph.Identifier == "164")
            {
                if (next == 141)
                {
                    nexts.Add(new Next(next) { Condition = BlanquetteDeVeau });
                }
                else
                {
                    nexts.Add(new Next(next));
                }
            }
            else if (paragraph.Identifier == "197")
            {
                if (next == 205)
                {
                    nexts.Add(new Next(next) { Condition = LettreDuBureau });
                }
                else
                {
                    nexts.Add(new Next(next));
                }
            }
            else if (paragraph.Identifier == "206")
            {
                if (next == 205)
                {
                    nexts.Add(new Next(next) { Condition = LettreDuBureau });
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
                "32", "80", "86", "90", "96", "102", "103", "104", "105",
                "151", "165", "181", "200", "204", "210", "212", "216",
                "219", "220", "223", "225", "229", "230", "236", "238"
                }.Contains(paragraph.Identifier))
            {
                paragraph.IsDead = true;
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
                    EchantillonDeLaPatisserie,
                    EchantillonDuHangar,
                    Bocal,
                    TubeAEssai,

                    TrousseauDeClefs,
                    LettreDuBureau,

                    BoiteAOutils,
                    BlanquetteDeVeau,
                    CrochetDeFer
                };
            }
            // else if (allNextIds.All(id => new[] { "18", "84", "100" }.Contains(id)))
            // {
            //     // do not need to remove item
            // }
            // else
            // {
            //     base.UseRemoveItems(book, chapter, paragraph, allNextIds);
            // }
        }

        public override void HandleHiddenNext(Paragraph paragraph, List<Next> nexts)
        {
            if (paragraph.Identifier == "173")
            {
                nexts.Add(new Next(185) { Condition = "hidden" });
            }
        }
    }
}