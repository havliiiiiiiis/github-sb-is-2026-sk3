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
