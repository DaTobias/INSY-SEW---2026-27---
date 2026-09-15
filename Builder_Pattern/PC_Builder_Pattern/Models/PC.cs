namespace PC_Builder_Pattern.Models;

public class PC
{
    public string Model { get; init; }
    public string Brand { get; init; }
    public string CPU { get; init; }
    public string GPU { get; init; }
    public string Motherboard { get; init; }

    internal PC(string model, string brand, string cpu, string gpu, string motherboard)
    {
        Model = model;
        Brand = brand;
        CPU = cpu;
        GPU = gpu;
        Motherboard = motherboard;
    }

    public void Info()
    {
        Console.WriteLine($"Model: {Model},  Brand: {Brand}, CPU: {CPU}, GPU: {GPU},  Motherboard: {Motherboard}");
    }
}