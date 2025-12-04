using System;

var lines = File.ReadAllLines("input");

var sum = 50;
var counter = 0;

foreach (var line in lines)
{
    var chars = line.ToArray();
    var value = int.Parse(new string(chars.Skip(1).ToArray()));
    if (chars[0] == 'R')
    {
        sum = (sum + value) % 100;
    }
    else
    {
        sum = (sum - value) % 100;
    }

    Console.WriteLine(sum);
    if (sum == 0)
    {
        counter++;
    }
}

Console.WriteLine(counter);