public class Anagram
{
    private readonly string _baseWord;
    private readonly string _sortedBase;

    public Anagram(string baseWord)
    {
        _baseWord = baseWord.ToLowerInvariant();
        _sortedBase = SortChars(baseWord);
    }

    public string[] FindAnagrams(string[] potentialMatches)
    {
        var results = new List<string>();

        foreach (string word in potentialMatches)
        {
            String sortedWord = SortChars(word);
            bool isSameWord =  string.Equals(_baseWord, word, StringComparison.OrdinalIgnoreCase) ;
            bool hasSameLetters = string.Equals(_sortedBase, sortedWord, StringComparison.OrdinalIgnoreCase);

            if (!isSameWord && hasSameLetters)
                results.Add(word);
        }

        return results.ToArray();
    }

    string SortChars(string s)
    {
        char[] c = s.ToLowerInvariant().ToCharArray();
        Array.Sort(c);
        return new string(c);
    }
}