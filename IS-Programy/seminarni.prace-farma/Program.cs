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
// Hlavicka programu
    static void ShowHeader()
    {
        Console.ForegroundColor = ConsoleColor.Green;

        Console.WriteLine("***************************************");
        Console.WriteLine("************ MOJE FARMA ***************");
        Console.WriteLine("***************************************");

        Console.ResetColor();

        Console.WriteLine($"Penize: {money} Kc");
        Console.WriteLine();
    }

    // Zobrazeni mapy farmy
    static void ShowFarm()
    {
        Console.WriteLine("============== MAPA FARMY ==============");
        Console.WriteLine();

        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                Plot plot = farm[row, col];

                if (plot.CropIndex == -1)
                {
                    Console.Write("[  ] ");
                }
                else
                {
                    string name = crops[plot.CropIndex].ShortName;

                    if (IsReady(plot))
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }
                    else if (plot.ReadyAt == null)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                    }

                    Console.Write($"[{name}] ");

                    Console.ResetColor();
                }
            }

            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("[  ] Prazdne pole");

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[MR] Pripravena k zalevani");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("[MR] Plodina roste");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("[MR] Pripravena ke sklizni");
        Console.ResetColor();

        Console.WriteLine();
        ShowCropProgress();
    }
// Zobrazeni casu rustu jednotlivych plodin
    static void ShowCropProgress()
    {
        Console.WriteLine("============== STAV PLODIN ==============");

        bool found = false;

        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                Plot plot = farm[row, col];

                if (plot.CropIndex != -1)
                {
                    found = true;

                    Crop crop = crops[plot.CropIndex];

                    Console.Write($"{crop.Name} na poli {row + 1},{col + 1}: ");

                    if (plot.ReadyAt == null)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Ceka na zalevani");
                    }
                    else if (IsReady(plot))
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("PRIPRAVENA KE SKLIZNI!");
                    }
                    else
                    {
                        double seconds =
                            (plot.ReadyAt.Value - DateTime.Now).TotalSeconds;

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"Roste - zbyva {Math.Ceiling(seconds)} sekund");
                    }

                    Console.ResetColor();
                }
            }
        }

        if (!found)
        {
            Console.WriteLine("Zatim nemate zadne zasazene plodiny.");
        }

        Console.WriteLine();
    }

    // Kontrola, jestli je plodina pripravena
    static bool IsReady(Plot plot)
    {
        return plot.CropIndex != -1 &&
               plot.ReadyAt != null &&
               DateTime.Now >= plot.ReadyAt.Value;
    }
// Hlavni menu
    static void ShowMenu()
    {
        Console.WriteLine("=============== MENU ===============");
        Console.WriteLine("1 - Zasadit plodinu");
        Console.WriteLine("2 - Zalevat plodinu");
        Console.WriteLine("3 - Sklidit plodinu");
        Console.WriteLine("4 - Obchod");
        Console.WriteLine("5 - Prodat urodu");
        Console.WriteLine("6 - Statistiky");
        Console.WriteLine("7 - Ulozit hru");
        Console.WriteLine("8 - Nacist hru");
        Console.WriteLine("0 - Ukoncit hru");
        Console.WriteLine("====================================");
    }

    // Zasazeni plodiny
    static void PlantCrop()
    {
        Console.Clear();

        Console.WriteLine("============== SAZENI ==============");

        ShowCropList();

        int choice = ReadNumber("Vyberte plodinu (1-6): ", 1, 6) - 1;

        if (seeds[choice] <= 0)
        {
            Console.WriteLine("Nemate dostatek seminek!");
            return;
        }

        int row = ReadNumber("Zadejte radek (1-5): ", 1, 5) - 1;
        int col = ReadNumber("Zadejte sloupec (1-5): ", 1, 5) - 1;

        Plot plot = farm[row, col];

        if (plot.CropIndex != -1)
        {
            Console.WriteLine("Toto pole uz je obsazene!");
            return;
        }

        plot.CropIndex = choice;
        plot.ReadyAt = null;

        seeds[choice]--;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Plodina byla uspesne zasazena!");
        Console.ResetColor();

        Console.WriteLine("Nyni ji muzete zalevat.");
    }

    // Zalevani plodiny a spusteni casovace
    static void WaterCrop()
    {
        Console.Clear();

        Console.WriteLine("============== ZALEVANI ==============");

        int row = ReadNumber("Radek pole (1-5): ", 1, 5) - 1;
        int col = ReadNumber("Sloupec pole (1-5): ", 1, 5) - 1;

        Plot plot = farm[row, col];

        if (plot.CropIndex == -1)
        {
            Console.WriteLine("Na tomto poli nic neroste!");
            return;
        }

        if (plot.ReadyAt != null)
        {
            Console.WriteLine("Tato plodina uz byla zalita!");
            return;
        }

        Crop crop = crops[plot.CropIndex];

        // Po zalevani se nastavi cas sklizne
        plot.ReadyAt = DateTime.Now.AddSeconds(crop.GrowthSeconds);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Plodina byla zalita!");
        Console.ResetColor();

        Console.WriteLine($"Za {crop.GrowthSeconds} sekund bude pripravena ke sklizni.");
    }

    // Sklizeni plodiny
    static void HarvestCrop()
    {
        Console.Clear();

        Console.WriteLine("============== SKLIZEN ==============");

        int row = ReadNumber("Radek pole (1-5): ", 1, 5) - 1;
        int col = ReadNumber("Sloupec pole (1-5): ", 1, 5) - 1;

        Plot plot = farm[row, col];

        if (plot.CropIndex == -1)
        {
            Console.WriteLine("Na tomto poli nic neroste!");
            return;
        }

        if (plot.ReadyAt == null)
        {
            Console.WriteLine("Nejprve musite plodinu zalevat!");
            return;
        }

        if (!IsReady(plot))
        {
            double seconds =
                Math.Ceiling((plot.ReadyAt.Value - DateTime.Now).TotalSeconds);

            Console.WriteLine($"Plodina jeste neni hotova. Zbyva {seconds} sekund.");
            return;
        }

        int cropIndex = plot.CropIndex;

        harvest[cropIndex]++;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Uspesne jste sklidili: {crops[cropIndex].Name}!");
        Console.ResetColor();

        // Policko se po sklizni uvolni
        plot.CropIndex = -1;
        plot.ReadyAt = null;
    }

    // Vypis nabidky plodin
    static void ShowCropList()
    {
        Console.WriteLine();

        for (int i = 0; i < crops.Length; i++)
        {
            Console.WriteLine(
                $"{i + 1} - {crops[i].Name} | Seminka: {crops[i].SeedPrice} Kc" +
                $" | Prodej: {crops[i].SellPrice} Kc" +
                $" | Rust: {crops[i].GrowthSeconds} sekund" +
                $" | Zasoba: {seeds[i]}");
        }

        Console.WriteLine();
    }

    // Nakup seminek
    static void Shop()
    {
        Console.Clear();

        Console.WriteLine("============== OBCHOD ==============");

        ShowCropList();

        int choice = ReadNumber("Co chcete koupit (1-6)? ", 1, 6) - 1;

        int amount = ReadNumber("Kolik balicku chcete koupit? ", 1, 100);

        int price = crops[choice].SeedPrice * amount;

        if (price > money)
        {
            Console.WriteLine("Nemate dostatek penez!");
            return;
        }

        money -= price;
        seeds[choice] += amount;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Nakup byl uspesny!");
        Console.ResetColor();

        Console.WriteLine($"Zaplatili jste {price} Kc.");
    }

    // Prodej sklizene urody
    static void SellHarvest()
    {
        Console.Clear();

        Console.WriteLine("============== PRODEJ URODY ==============");

        for (int i = 0; i < crops.Length; i++)
        {
            Console.WriteLine($"{i + 1} - {crops[i].Name}: {harvest[i]} ks");
        }

        int choice = ReadNumber("Co chcete prodat (1-6)? ", 1, 6) - 1;

        if (harvest[choice] <= 0)
        {
            Console.WriteLine("Tuto plodinu nemate na sklade!");
            return;
        }

        int amount = ReadNumber(
            "Kolik kusu chcete prodat? ",
            1,
            harvest[choice]);

        int earned = amount * crops[choice].SellPrice;

        harvest[choice] -= amount;
        money += earned;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Prodej byl uspesny! Vydelali jste {earned} Kc.");
        Console.ResetColor();
    }

    // Statistiky
    static void ShowStatistics()
    {
        Console.Clear();

        Console.WriteLine("============== STATISTIKY ==============");

        Console.WriteLine($"Penize: {money} Kc");

        Console.WriteLine();
        Console.WriteLine("Zasoba seminek:");

        for (int i = 0; i < crops.Length; i++)
        {
            Console.WriteLine($"{crops[i].Name}: {seeds[i]} ks");
        }

        Console.WriteLine();
        Console.WriteLine("Sklizena uroda:");

        for (int i = 0; i < crops.Length; i++)
        {
            Console.WriteLine($"{crops[i].Name}: {harvest[i]} ks");
        }

        Console.WriteLine();
        Console.WriteLine("Zasazene plodiny:");

        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                Plot plot = farm[row, col];

                if (plot.CropIndex != -1)
                {
                    Console.WriteLine(
                        $"{crops[plot.CropIndex].Name} - pole {row + 1},{col + 1}");
                }
            }
        }
    }
// Ulozeni hry do JSON souboru
    static void SaveGame()
    {
        try
        {
            SaveData data = new SaveData();

            data.Money = money;
            data.Seeds = seeds;
            data.Harvest = harvest;

            data.Plots = new PlotSave[25];

            int index = 0;

            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    Plot plot = farm[row, col];

                    double remaining = 0;

                    if (plot.ReadyAt != null)
                    {
                        remaining = Math.Max(
                            0,
                            (plot.ReadyAt.Value - DateTime.Now).TotalSeconds);
                    }

                    data.Plots[index] = new PlotSave
                    {
                        CropIndex = plot.CropIndex,
                        RemainingSeconds = remaining
                    };

                    index++;
                }
            }

            string json = JsonSerializer.Serialize(data);

            File.WriteAllText("farm_save.json", json);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Hra byla uspesne ulozena!");
            Console.ResetColor();
        }
        catch (Exception)
        {
            Console.WriteLine("Hru se nepodarilo ulozit.");
        }
    }
// Nacteni hry ze souboru
    static void LoadGame()
    {
        try
        {
            if (!File.Exists("farm_save.json"))
            {
                Console.WriteLine("Ulozena hra nebyla nalezena!");
                return;
            }

            string json = File.ReadAllText("farm_save.json");

            SaveData? data = JsonSerializer.Deserialize<SaveData>(json);

            if (data == null ||
                data.Money < 0 ||
                data.Money > 100000000 ||
                data.Seeds == null ||
                data.Harvest == null ||
                data.Plots == null ||
                data.Seeds.Length != 6 ||
                data.Harvest.Length != 6 ||
                data.Plots.Length != 25)
            {
                Console.WriteLine("Ulozena hra obsahuje neplatna data!");
                return;
            }

            for (int i = 0; i < 6; i++)
            {
                if (data.Seeds[i] < 0 ||
                    data.Seeds[i] > 1000000 ||
                    data.Harvest[i] < 0 ||
                    data.Harvest[i] > 1000000)
                {
                    Console.WriteLine("Ulozena hra obsahuje neplatne hodnoty!");
                    return;
                }
            }

            foreach (PlotSave savedPlot in data.Plots)
            {
                if (savedPlot == null ||
                    savedPlot.CropIndex < -1 ||
                    savedPlot.CropIndex >= crops.Length ||
                    double.IsNaN(savedPlot.RemainingSeconds) ||
                    double.IsInfinity(savedPlot.RemainingSeconds) ||
                    savedPlot.RemainingSeconds < 0 ||
                    savedPlot.RemainingSeconds > 1000000 ||
                    (savedPlot.CropIndex == -1 &&
                     savedPlot.RemainingSeconds != 0))
                {
                    Console.WriteLine("Ulozena hra obsahuje neplatne udaje o polich!");
                    return;
                }
            }

            money = data.Money;
            seeds = data.Seeds;
            harvest = data.Harvest;

            int index = 0;

            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    PlotSave savedPlot = data.Plots[index];

                    farm[row, col].CropIndex = savedPlot.CropIndex;

                    if (savedPlot.CropIndex == -1)
                    {
                        farm[row, col].ReadyAt = null;
                    }
                    else
                    {
                        // Po nacteni pokracuje odpocet zbyvajicim casem
                        farm[row, col].ReadyAt =
                            DateTime.Now.AddSeconds(savedPlot.RemainingSeconds);
                    }

                    index++;
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Hra byla uspesne nactena!");
            Console.ResetColor();
        }
        catch (Exception)
        {
            Console.WriteLine("Hru se nepodarilo nacist!");
        }
    }
// Bezpecne zadavani cisel
    static int ReadNumber(string message, int min, int max)
    {
        int number;

        while (true)
        {
            Console.Write(message);

            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out number) &&
                number >= min &&
                number <= max)
            {
                return number;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(
                $"Neplatny vstup! Zadejte cele cislo od {min} do {max}.");

            Console.ResetColor();
        }
    }

    // Pauza pred navratem do menu
    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Stisknete Enter pro pokracovani...");
        Console.ReadLine();
    }
}
