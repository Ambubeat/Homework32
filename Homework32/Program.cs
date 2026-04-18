using System;
using System.Linq;

Console.Write("Enter side length: ");
int size = int.Parse(Console.ReadLine());
Console.Write("Enter symbol: ");
char symbol = char.Parse(Console.ReadLine());
DrawSquare(size, symbol);

Console.Write("Enter number: ");
int num = int.Parse(Console.ReadLine());
Console.WriteLine(IsPalindrome(num) ? "Palindrome" : "Not palindrome");

int[] original = { 1, 2, 6, -1, 88, 7, 6 };
int[] filter = { 6, 88, 7 };
int[] result = FilterArray(original, filter);
Console.Write("Result: ");
for (int i = 0; i < result.Length; i++)
{
    Console.Write(result[i] + " ");
}
Console.WriteLine();

Website site = new Website();
site.Input();
site.Output();

Magazine mag = new Magazine();
mag.Input();
mag.Output();

Store store = new Store();
store.Input();
store.Output();

Reservoir tank = new Reservoir(100, "Steel");
tank.Fill(120);
tank.Info();
tank.Empty();
tank.Info();

void DrawSquare(int size, char symbol)
{
    for (int i = 0; i < size; i++)
    {
        for (int j = 0; j < size; j++)
        {
            Console.Write(symbol);
        }
        Console.WriteLine();
    }
}

bool IsPalindrome(int number)
{
    string str = number.ToString();
    string reversed = new string(str.Reverse().ToArray());
    return str == reversed;
}

int[] FilterArray(int[] original, int[] filter)
{
    int[] temp = new int[original.Length];
    int count = 0;
    for (int i = 0; i < original.Length; i++)
    {
        bool found = false;
        for (int j = 0; j < filter.Length; j++)
        {
            if (original[i] == filter[j])
            {
                found = true;
                break;
            }
        }
        if (!found)
        {
            temp[count] = original[i];
            count++;
        }
    }
    int[] result = new int[count];
    for (int i = 0; i < count; i++)
    {
        result[i] = temp[i];
    }
    return result;
}

class Website
{
    private string name;
    private string path;
    private string description;
    private string ip;

    public void Input()
    {
        Console.Write("Name: ");
        name = Console.ReadLine();
        Console.Write("Path: ");
        path = Console.ReadLine();
        Console.Write("Description: ");
        description = Console.ReadLine();
        Console.Write("IP: ");
        ip = Console.ReadLine();
    }

    public void Output()
    {
        Console.WriteLine($"\nName: {name}");
        Console.WriteLine($"Path: {path}");
        Console.WriteLine($"Description: {description}");
        Console.WriteLine($"IP: {ip}");
    }

    public string GetName() => name;
    public void SetName(string value) => name = value;
}

class Magazine
{
    private string name;
    private int year;
    private string description;
    private string phone;
    private string email;

    public void Input()
    {
        Console.Write("Name: ");
        name = Console.ReadLine();
        Console.Write("Year: ");
        year = int.Parse(Console.ReadLine());
        Console.Write("Description: ");
        description = Console.ReadLine();
        Console.Write("Phone: ");
        phone = Console.ReadLine();
        Console.Write("Email: ");
        email = Console.ReadLine();
    }

    public void Output()
    {
        Console.WriteLine($"\nName: {name}");
        Console.WriteLine($"Year: {year}");
        Console.WriteLine($"Description: {description}");
        Console.WriteLine($"Phone: {phone}");
        Console.WriteLine($"Email: {email}");
    }
}

class Store
{
    private string name;
    private string address;
    private string profile;
    private string phone;
    private string email;

    public void Input()
    {
        Console.Write("Store name: ");
        name = Console.ReadLine();
        Console.Write("Address: ");
        address = Console.ReadLine();
        Console.Write("Profile: ");
        profile = Console.ReadLine();
        Console.Write("Phone: ");
        phone = Console.ReadLine();
        Console.Write("Email: ");
        email = Console.ReadLine();
    }

    public void Output()
    {
        Console.WriteLine($"\nName: {name}");
        Console.WriteLine($"Address: {address}");
        Console.WriteLine($"Profile: {profile}");
        Console.WriteLine($"Phone: {phone}");
        Console.WriteLine($"Email: {email}");
    }
}

class Reservoir
{
    private double capacity;
    private string material;
    private double currentVolume;

    public Reservoir(double capacity)
    {
        this.capacity = capacity;
        this.material = "Unknown";
        currentVolume = 0;
    }

    public Reservoir(double capacity, string material)
    {
        this.capacity = capacity;
        this.material = material;
        currentVolume = 0;
    }

    public Reservoir(double capacity, string material, double currentVolume)
    {
        this.capacity = capacity;
        this.material = material;
        this.currentVolume = currentVolume > capacity ? capacity : currentVolume;
    }

    public void Fill(double amount)
    {
        if (currentVolume + amount > capacity)
        {
            Console.WriteLine("Overflow! Filling to maximum");
            currentVolume = capacity;
        }
        else
        {
            currentVolume += amount;
        }
    }

    public void Empty()
    {
        currentVolume = 0;
        Console.WriteLine("Reservoir is empty");
    }

    public void Info()
    {
        Console.WriteLine($"Capacity: {capacity}");
        Console.WriteLine($"Material: {material}");
        Console.WriteLine($"Current: {currentVolume}");
    }
}
