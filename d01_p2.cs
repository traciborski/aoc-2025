using System;

var lines = File.ReadAllLines("input");

var sum = 50;
var counter = 0;

foreach (var line in lines)
{
    var chars = line.ToArray();
    var value = int.Parse(new string(chars.Skip(1).ToArray()));
    var old_sum = sum;

    var part_sum = sum % 100;
    
    var incr = 0;

    if (chars[0] == 'R')
    {
        if (part_sum < 0)
            part_sum += 100;

        sum = sum + value;
        incr = part_sum + value;
    }
    else
    {
        if (part_sum > 0)
            part_sum -= 100;
        sum = sum - value;
        incr = part_sum - value;
    }

    var diff = incr / 100;
    counter += Math.Abs(diff);
    Console.WriteLine($"{part_sum} L{value} {incr} - {diff} {counter}");
}

Console.WriteLine(counter);
