int n = int.Parse(Console.ReadLine());

int totalSum = 0;
int max = int.MinValue;

for (int i = 0; i < n; i++)
{
    int number = int.Parse(Console.ReadLine());
    totalSum += number;

    if (number > max)
    {
        max = number;
    }
}

int sumWithoutMax = totalSum - max;

if (max == sumWithoutMax)
{
    Console.WriteLine("Yes");
    Console.WriteLine($"Sum = {max}");
}
else
{
    int diff = Math.Abs(max - sumWithoutMax);
    Console.WriteLine("No");
    Console.WriteLine($"Diff = {diff}");
}