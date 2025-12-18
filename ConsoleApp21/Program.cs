using System;

var random = new Random();
int[,] arrange = new int[5, 5];
int max = arrange[0, 0];
int secmax = arrange[0, 0];

for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        arrange[i, j] = random.Next(-10, 10);
    }
}

for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        Console.Write(arrange[i, j] + " ");
    }
    Console.WriteLine();
}

for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        if (arrange[i, j] > max)
        {
            secmax = max;
            max = arrange[i, j];
        }
        else if (arrange[i, j] > secmax && arrange[i, j] < max)
        {
            secmax = arrange[i, j];
        }
    }
}

Console.WriteLine();
Console.WriteLine($"max elemnt: {max}");
Console.WriteLine($"second max elemnt: {secmax}");
