// code 1
{
int attendance = 16;

if (attendance >= 18)
{
    Console.WriteLine("You are eligible.");
}
else
{
    Console.WriteLine("You are not eligible.");
}
}

// code 2
{
int attendance = 80;

string status = (attendance >= 75) ? "Pass" : "Detained";

Console.WriteLine("You are " + status);
}

// code 3
{
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"Attempt {i}");
}
}

// code 4
{
int battery = 10;

while (battery > 0)
{
    Console.WriteLine($"Your battery percentage is {battery}");

    battery--;
}
}

// code 5
{
string[] squads =
{
    "Quantum Compiler",
    "Stark stack",
    "Binary Marvels"
};

foreach (var squad in squads)
{
    Console.WriteLine(squad);
}
}

// code 6
{
Console.Write("Enter your name: ");
string? name = Console.ReadLine();

Console.Write("Enter your birth year: ");
int.TryParse(Console.ReadLine(), out int birthYear);

Console.WriteLine($"Hi {name}, you are roughly {2026 - birthYear} years old.");
}

// code 7
{
var attempt = 3;

start:

Console.WriteLine("Enter your name: ");

string? name = Console.ReadLine();

if (string.IsNullOrEmpty(name))
{
    attempt--;

    if (attempt == 0)
    {
        goto attemptCompleted;
    }
    else
    {
        Console.WriteLine($"You have {attempt} attempts remaining.");
    }

    goto start;
}

Console.Write("Enter your birth year (yyyy): ");

int.TryParse(Console.ReadLine(), out int birthYear);

// String Interpolation ($)
Console.WriteLine(
    $"Hey {name}, you are roughly {DateTime.Now.Year - birthYear} years old."
);



attemptCompleted:

Console.WriteLine(
    "Your all attempts are over. Please try after some time. Thank you."
);
}
