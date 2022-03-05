using System;
using System.Collections.Generic;

namespace epub2json
{
    abstract class BookBase
    {
        public virtual void UseComputer(string allLines, ref string image, List<Next> nexts)
        {
            Console.WriteLine(allLines);
            throw new Exception();
        }

        public virtual void UseInventory(Paragraph paragraph, string allLines)
        {
            Console.WriteLine("Inventaire {0}", paragraph.Identifier);
            throw new Exception(allLines);
        }

        public virtual void UseOwns(Paragraph paragraph, int next, List<Next> nexts, string allLines)
        {
            Console.WriteLine("Owns ({0}) : {1}", paragraph.Identifier, allLines);
        }
    }
}
