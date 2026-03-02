int n = int.Parse(Console.ReadLine());

double oddSum = 0;
double oddMin = double.MaxValue;
double oddMax = double.MinValue;

double evenSum = 0;
double evenMin = double.MaxValue;
double evenMax = double.MinValue;

for (int i = 1; i <= n; i++)
{
    double number = double.Parse(Console.ReadLine());

    if (i % 2 == 0)
    {
        evenSum += number;

        if (number < evenMin)
        {
            evenMin = number;
        }
        if (number > evenMax)
        {
            evenMax = number;
        }
    }
    else
    {
        oddSum += number;

        if (number < oddMin)
        {
            oddMin = number;
        }
        if (number > oddMax)
        {
            oddMax = number;
        }
    }
}

Console.WriteLine("OddSum={0:F2},", oddSum);
Console.WriteLine("OddMin={0},", oddMin == double.MaxValue ? "No" : oddMin.ToString("F2"));
Console.WriteLine("OddMax={0},", oddMax == double.MinValue ? "No" : oddMax.ToString("F2"));
Console.WriteLine("EvenSum={0:F2},", evenSum);
Console.WriteLine("EvenMin={0},", evenMin == double.MaxValue ? "No" : evenMin.ToString("F2"));
Console.WriteLine("EvenMax={0}", evenMax == double.MinValue ? "No" : evenMax.ToString("F2"));
 