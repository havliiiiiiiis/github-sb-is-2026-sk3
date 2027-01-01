using System;
using System.IO;
using System.Text.Json;

// Informace o jednom políčku farmy
class Plot
{
    public int CropIndex = -1;
    public DateTime? ReadyAt = null;
}

// Informace o jednotlivých plodinách
class Crop
{
    public string Name;
    public string ShortName;
    public int SeedPrice;
    public int SellPrice;
    public int GrowthSeconds;

    public Crop(string name, string shortName, int seedPrice,
        int sellPrice, int growthSeconds)
    {
        Name = name;
        ShortName = shortName;
        SeedPrice = seedPrice;
        SellPrice = sellPrice;
        GrowthSeconds = growthSeconds;
    }
}

// Data jednoho políčka pro ulozeni do souboru
class PlotSave
{
    public int CropIndex { get; set; }
    public double RemainingSeconds { get; set; }
}

// Data cele ulozene hry
class SaveData
{
    public int Money { get; set; }
    public int[] Seeds { get; set; } = Array.Empty<int>();
    public int[] Harvest { get; set; } = Array.Empty<int>();
    public PlotSave[] Plots { get; set; } = Array.Empty<PlotSave>();
}
class Program
{
    static string again = "a";

    static int money = 300;

    // Farma ma 5 radku a 5 sloupcu
    static Plot[,] farm = new Plot[5, 5];

    // Zasoby seminek a sklizene urody
    static int[] seeds = { 5, 3, 5, 2, 2, 2 };
    static int[] harvest = new int[6];

    // Nabidka plodin
    static Crop[] crops =
    {
        new Crop("Mrkev", "MR", 10, 25, 5),
        new Crop("Brambory", "BR", 15, 40, 10),
        new Crop("Psenice", "PS", 8, 20, 7),
        new Crop("Jahody", "JA", 30, 80, 15),
        new Crop("Rajcata", "RA", 20, 55, 12),
        new Crop("Kukurice", "KU", 25, 65, 12)
    };

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Hlavni cyklus podle tve sablony
        while (again.ToLower() == "a")
        {
            Console.Clear();

            InitializeFarm();

            money = 300;
            seeds = new int[] { 5, 3, 5, 2, 2, 2 };
            harvest = new int[6];

            bool running = true;

            while (running)
            {
                Console.Clear();

                ShowHeader();
                ShowFarm();
                ShowMenu();

                int choice = ReadNumber("Vyberte akci: ", 0, 8);

                switch (choice)
                {
                    case 1:
                        PlantCrop();
                        break;

                    case 2:
                        WaterCrop();
                        break;

                    case 3:
                        HarvestCrop();
                        break;

                    case 4:
                        Shop();
                        break;

                    case 5:
                        SellHarvest();
                        break;

                    case 6:
                        ShowStatistics();
                        break;

                    case 7:
                        SaveGame();
                        break;

                    case 8:
                        LoadGame();
                        break;

                    case 0:
                        SaveGame();
                        running = false;
                        break;
                }

                if (running)
                {
                    Pause();
                }
            }

            Console.Clear();

            Console.WriteLine("***************************************");
            Console.WriteLine("Hra byla ukoncena.");
            Console.WriteLine("***************************************");
            Console.WriteLine();

            Console.WriteLine("Pro opakovani programu stisknete klavesu a.");
            Console.WriteLine("Jakoukoliv jinou klavesou program ukoncite.");
            Console.WriteLine();

            Console.Write("Chcete program spustit znovu? ");
            again = Console.ReadLine() ?? "";
        }
    }

    // Vytvoreni prazdne farmy
    static void InitializeFarm()
    {
        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                farm[row, col] = new Plot();
            }
        }
    }
