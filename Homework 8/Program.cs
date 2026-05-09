using System.Text;


var stringWorker = new StringWorker();
Console.WriteLine(stringWorker.Concatenate("Hello, ", "world!"));
Console.WriteLine(stringWorker.GreetUser("Igor", 37));
Console.WriteLine(stringWorker.StringInfo("Nowadays"));
Console.WriteLine(stringWorker.StringInfo("Nowadays"));
Console.WriteLine(stringWorker.Substring("Nowadays"));
var stringArray = new string[] {"Hello,", "world", "Igor"};
Console.WriteLine(stringWorker.GetStringBuilder(stringArray));
Console.WriteLine(stringWorker.ReplaceWords("Я сделал этот метод и я сделал это задание", "сделал", "купил"));

public class StringWorker 
{
    public string Concatenate(string item1, string item2)
    {
        var stringBuilder = new StringBuilder();
        stringBuilder.Append(item1);
        stringBuilder.Append(item2);
        return stringBuilder.ToString();
    }

    public string GreetUser(string name, int age)
    {
        return $"Hello, {name}!\nYou are {age} years old.";
    }

    public string StringInfo(string str)
    {
        return string.Format("Info:\nUpper -> {0}\nLower -> {1}", str.ToUpper(), str.ToLower());
    }

    public string Substring(string str)
    {
        return str.Substring(0, 5);
    }

    public StringBuilder GetStringBuilder(string[] strings)
    {
        var stringBuilder = new StringBuilder();
        for (int i = 0; i < strings.Length; i++)
        {
            if (strings.Length - 1 == i)
            {

                stringBuilder.Append($"{strings[i]}");
            }
            else
            {
                stringBuilder.Append($"{strings[i]} ");
            }
        }
        return stringBuilder;
    }

    public string ReplaceWords(string inputString, string wordToReplace, string replacementWord)
    {
        return inputString.Replace(wordToReplace, replacementWord);
    }
}
