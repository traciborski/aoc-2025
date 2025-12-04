using System;

var line = File.ReadAllText("input");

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

bool IsInvalid(long n)
{
    var word = n.ToString();
    if (word.Length % 2 == 1)
        return false;
    var p1 = word.Substring(0, word.Length / 2);
    var p2 = word.Substring(word.Length / 2, word.Length / 2);
    return p1 == p2;
}