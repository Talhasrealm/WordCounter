using System;
using System.Collections.Generic;

namespace Version1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter folder path:");

            string folderPath = Console.ReadLine();

            FileReader reader = new FileReader();
            TextProcessor processor = new TextProcessor();
            WordCounter counter = new WordCounter();

            List<string> allWords = new List<string>();

            try
            {
                List<string> contents = reader.ReadTextFiles(folderPath);

                foreach (string content in contents)
                {
                    List<string> words = processor.ProcessText(content);
                    allWords.AddRange(words);
                }

                Dictionary<string, int> result = counter.CountWords(allWords);

                Console.WriteLine("\nWord Frequencies:\n");

                foreach (KeyValuePair<string, int> entry in result)
                {
                    Console.WriteLine($"{entry.Key} : {entry.Value}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}