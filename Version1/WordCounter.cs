using System.Collections.Generic;

namespace Version1
{
    public class WordCounter
    {
        public Dictionary<string, int> CountWords(List<string> words)
        {
            Dictionary<string, int> wordFrequency = new Dictionary<string, int>();

            foreach (string word in words)
            {
                if (wordFrequency.ContainsKey(word))
                {
                    wordFrequency[word]++;
                }
                else
                {
                    wordFrequency[word] = 1;
                }
            }

            return wordFrequency;
        }
    }
}