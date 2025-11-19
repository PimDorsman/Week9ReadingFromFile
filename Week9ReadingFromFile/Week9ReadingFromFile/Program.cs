
string fileDirectoryPath = @"S:\TTK\Programming for beginners\data";
string fileName = "chuck.txt";

string fullFilePath = Path.Combine(fileDirectoryPath, fileName);

ReadFromFile(fullFilePath);

static void DisplayDataFromArray(string[] someArray)
{
    foreach (string line in someArray)
        Console.WriteLine(line);
}

static void ReadFromFile(string filePath)
{
    if (File.Exists(filePath))
    {
        string[] tempArray = File.ReadAllLines(filePath);
        Console.WriteLine($"There are {tempArray.Length} jokes in the file.");
        Console.WriteLine("Do you want to see all lines or a random one?");
        string userChoice = Console.ReadLine();

        if (userChoice == "all")
        {
            DisplayDataFromArray(tempArray);
        }
        else if (userChoice == "random")
        {
            DisplayRandomElement(tempArray);
        }
        else
        {
            Console.WriteLine("Try Again");
        }
    }
    else
    {
        Console.WriteLine($"File  does not exist in.");
    }
}

static void DisplayRandomElement(string[] someArray)
{
    Random rnd = new Random();
    int randomIndex = rnd.Next(0, someArray.Length);
    Console.WriteLine(someArray[randomIndex]);
}