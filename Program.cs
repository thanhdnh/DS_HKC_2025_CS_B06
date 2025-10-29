internal class Program
{
    static bool KTPalindrome(string s)
    {
        for (int i = 0; i <= (s.Length - 1) / 2; i++)
            if (s[i] != s[s.Length - 1 - i])
                return false;
        return true;
    }
    static string ReverseString(string s)
    {
        string result = "";
        for (int i = s.Length - 1; i >= 0; i--)
            result = result + s[i];
        return result;
    }
    static string FilterString(string s)
    {

    }
    static int[] CountFreq(string s)//s="haaaa"
    {
        string r = FilterString(s);//r="ha"
        int[] freq = new int[r.Length];
        //Viết thêm....
        return freq;
    }
    private static void Main(string[] args)
    {
        string s = "haa";
        //Console.Write(KTPalindrome(s));
        Console.Write(ReverseString(s));
    }
}