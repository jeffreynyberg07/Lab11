// Lab 11: School Fair Prize Wheel
// Topics: Random and text files
// Name: Jeffrey Nyberg

using System.Formats.Tar;

public class School_Fair_Prize_Wheel
{
// TODO 5: Write the main program here.
// 1. Ask for a name: "Enter a name (or press Enter to stop): "
// 2. While the name is not empty:
//      - call SpinWheel to get a prize
//      - print the name and the prize, like:  Ana got: Sticker Pack
//      - call SaveWinner to save it
//      - ask for the next name
// 3. After the loop, call ShowWinners.
// 4. Print "=== Prize Report ===". Use a foreach loop over the prizes array.
//    For each prize, call CountPrize and print it, like:  Sticker Pack: 3

static void Main()
{
    string[] prizes = { "Free Pizza Slice", "Sticker Pack", "Water Bottle", "Snow College T-Shirt", "Try Again" };
    Random rand = new Random();
    string path = "winners.txt";
    Console.WriteLine("=== School Fair Prize Wheel ===");

    Console.Write("Enter a name (or press Enter to stop): ");
    string name = Console.ReadLine();
    while (name != "")
    {
        string prize = SpinWheel(prizes, prizes.Length);
        Console.WriteLine(name + " got: " + prize);
        SaveWinner(path, name, prize);

        Console.WriteLine();
        Console.Write("Enter a name (or press Enter to stop): ");
        name = Console.ReadLine();
    }
    Console.WriteLine();
    Console.WriteLine("=== All Winners ===");
    ShowWinners(path);

    Console.WriteLine();
    Console.WriteLine("=== Prize Report ===");
    foreach (string prize in prizes)
    {
        Console.WriteLine(prize + ": " + CountPrize(path,prize));
    }


}

// ---------------- Methods ----------------
// For each method: fill in the blanks, remove the // marks, then write the body.

// TODO 1: SpinWheel
// Pick one random prize from the prizes array and return it.
//
static string SpinWheel(string[] prizes, int rand)
{
    Random random = new Random();
    return prizes[random.Next(0,rand)];
}

// TODO 2: SaveWinner
// Add one line to the end of the file, like:  Ana - Sticker Pack

static void SaveWinner(string path, string name, string prize)
{
    File.AppendAllText(path, name + " - " + prize + "\n");
}

// TODO 3: ShowWinners
// If the file is there: print every line, then print "Total spins: " and the number of lines.
// If the file is not there: print "No winners yet."
//
static void ShowWinners(string path)
{
    if (File.Exists(path))
    {
        string[] winners = File.ReadAllLines(path);
        foreach (string winner in winners)
        {
            Console.WriteLine(winner);
        }
        Console.WriteLine("Total spins: " + winners.Length);
    }
    else
    {
        Console.WriteLine("No winners yet.");
    }

}

// TODO 4: CountPrize
// Return how many lines in the file end with the given prize.
// If the file is not there, return 0.
//
static int CountPrize(string path, string prize)
{
    int counter = 0;
    if (File.Exists(path))
    {
        string[] winners = File.ReadAllLines(path);
        foreach (string line in winners)
        {
            if (line.EndsWith(prize) == true)
            {
                counter++;
            }
        }
        return counter;

    }
    else {return 0;}
}
}