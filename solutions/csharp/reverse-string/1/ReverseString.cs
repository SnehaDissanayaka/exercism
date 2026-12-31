public static class ReverseString
{
    public static string Reverse(string input)
    {
        char[] inputArray = input.ToCharArray();
        Array.Reverse(inputArray);
        string reversed = new string(inputArray);
        return reversed;
    }
}