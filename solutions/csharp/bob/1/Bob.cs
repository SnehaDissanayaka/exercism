using System.Linq;

public static class Bob
{
    public static string Response(string statement)
    {
        statement = statement.Trim();

        if (statement.Length == 0)
            return "Fine. Be that way!";

        bool isQuestion = statement.EndsWith('?');
        bool isYelling = statement.Any(char.IsLetter) && !statement.Any(char.IsLower);

        if (isQuestion && isYelling)
            return "Calm down, I know what I'm doing!";
        if (isYelling)
            return "Whoa, chill out!";
        if (isQuestion)
            return "Sure.";

        return "Whatever.";
    }
}