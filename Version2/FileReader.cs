using System.Collections.Generic;
using System.IO;

namespace Version2
{
    public class FileReader
    {
        public List<string> ReadTextFiles(string folderPath)
        {
            List<string> contents = new List<string>();

            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException("Directory not found.");
            }

            string[] files = Directory.GetFiles(folderPath, "*.txt");

            foreach (string file in files)
            {
                string text = File.ReadAllText(file);
                contents.Add(text);
            }

            return contents;
        }
    }
}