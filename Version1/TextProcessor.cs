using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Version1
{
    public class TextProcessor
    {
        public List<string> ProcessText(string text)
        {
            List<string> wordsList = new List<string>();

            string[] words = Regex.Split(text.ToLower(), @"\W+");

            foreach (string word in words)
            {
                if (!string.IsNullOrWhiteSpace(word))
                {
                    wordsList.Add(word);
                }
            }

            return wordsList;
        }
    }
}