using System;

var line = File.ReadAllText(args[0]);

var ranges = line.Split(',');

long sum = 0L;

foreach (var range in ranges)
{
    var bounds = range.Split('-');
    var start = long.Parse(bounds[0]);
    var end = long.Parse(bounds[1]);


    for (var i = start; i <= end; i++)
    {
        if (IsInvalid(i))
            sum += i;
    }

}

Console.WriteLine(sum);


bool IsInvalid2(string word, int length)
{
    if (word.Length % length != 0) return false;
    string unit = word.Substring(0, length);
    for (int i = length; i <= word.Length - length; i += length)
        if (word.Substring(i, length) != unit) return false;
    return true;
}

bool IsInvalid(long n)
{
    var word = n.ToString();

    for (int length = 1; length <= word.Length / 2; length++)
    {
        if (IsInvalid2(word, length))
            return true;
    }

    return false;
}
