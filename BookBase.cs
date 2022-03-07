using System;
using System.Collections.Generic;
using System.Linq;

namespace epub2json
{
    abstract class BookBase
    {
        public virtual void HandleComputer(string allLines, ref string image, List<Next> nexts)
        {
            Console.WriteLine(allLines);
            throw new Exception();
        }

        public virtual void HandleInventory(Paragraph paragraph, string allLines)
        {
            Console.WriteLine("Inventory ({0})", paragraph.Identifier);
            throw new Exception(allLines);
        }

        public virtual void HandleOwns(Paragraph paragraph, int next, List<Next> nexts, string allLines)
        {
            Console.WriteLine("Owns ({0}) : {1}", paragraph.Identifier, allLines);
        }

        public virtual void HandleDead(Paragraph paragraph, string allLines)
        {
            Console.WriteLine("Dead ({0}) : {1}", paragraph.Identifier, allLines);
        }

        public virtual void UseRemoveItems(Book book, Chapter chapter, Paragraph paragraph, List<string> allNextIds)
        {
            Console.WriteLine("Dead ({0}/{1}) -> {2}", chapter.Identifier, paragraph.Identifier, string.Join('-', allNextIds));

            var prevChapters = book.Chapters.Where(c => c.Identifier <= chapter.Identifier);
            foreach(var prevChapter in prevChapters)
            {
                var allParagraphsItems = prevChapter.Paragraphs.Where(p => p.ChooseItems != null);
                foreach(var paragraphItems in allParagraphsItems)
                {
                    Console.WriteLine("\tItem ({0}/{1}): {2}", prevChapter.Identifier, paragraphItems.Identifier, string.Join(" || ", paragraphItems.ChooseItems));
                }
            }
        }

        public abstract void HandleHiddenNext(Paragraph paragraph, List<Next> nexts);
    }
}
