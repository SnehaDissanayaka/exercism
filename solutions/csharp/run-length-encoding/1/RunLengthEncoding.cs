using System.Text;

public static class RunLengthEncoding
{
    public static string Encode(string input)
    {
        List<(char Letter, int Count)> letterGroups = [];
        char? lastLetter = null;
        foreach (var letter in input)
        {
            if(lastLetter == letter)
            {
                letterGroups[^1] = (letter, letterGroups[^1].Count + 1);
            }
            else
            {
                letterGroups.Add((letter,1));
                lastLetter = letter;
            }
        }

        var encoded = new StringBuilder();

        foreach (var (letter, count) in letterGroups)
        {
            if (count > 1)
            {
                encoded.Append(count);
            }
            encoded.Append(letter);
        }

        return encoded.ToString();
    }

    public static string Decode(string input)
    {
        char[] inputArray = input.ToCharArray(); 
        StringBuilder output = new StringBuilder("");
        var i = 0;
        while ( i < inputArray.Length)
        {
            if (!char.IsDigit(inputArray[i]))
            {
                output.Append(inputArray[i],1);
            }
            else
            {
                string timesRepeatedSt = char.ToString(inputArray[i]);
                int j = i + 1;
                while (char.IsDigit(inputArray[j]))
                {
                    timesRepeatedSt += inputArray[j];
                    j++;
                }
                int timesRepeated = int.Parse(timesRepeatedSt);
                output.Append(inputArray[j],timesRepeated);
                i=j;
            }
            i++;
        }
        string result = output.ToString();
        return result;
    }
}
