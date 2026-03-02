int n = int.Parse(Console.ReadLine());
int salary = int.Parse(Console.ReadLine());

if (n < 1 || n > 10)
{
    Console.WriteLine("Invalid open tabs in browser.");
}

if (salary < 500 || salary > 1500)
{
    Console.WriteLine("Invalid salary.");
}

for (int i = 0; i < n; i++)
{
    string site = Console.ReadLine();

    switch (site)
    {
        case "Facebook":
            salary -= 150;
            break;

        case "Instagram":
            salary -= 100;
            break;
        case "Reddit":
            salary -= 50;
            break;
    }

    if (salary <= 0)
    {
        Console.WriteLine("You have lost your salary");
        return;
    }
}

Console.WriteLine(salary);
