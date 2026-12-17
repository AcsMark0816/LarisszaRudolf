using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace larisszaWpfRudolf
{
    internal class Model
    {
        private string _filename = "reindeer.txt";
        public List<string> LoadReinders()
        {
            return File.ReadAllLines(_filename).ToList();
        }
        public void SaveReinders(List<string> lista)
        {
            File.WriteAllLines(_filename, lista);
        }
    }
}

