using System;
using System.Management;

namespace BatteryHealthApp
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("🔋 Laptop Battery Health Checker");
                Console.WriteLine("---------------------------------\n");

                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Battery"))
                {
                    foreach (var battery in searcher.Get())
                    {
                        string name = battery["Name"]?.ToString() ?? "Unknown";
                        string status = battery["BatteryStatus"]?.ToString() ?? "N/A";
                        string manufacturer = battery["Manufacturer"]?.ToString() ?? "Unknown";

                        // Try to fetch capacity values
                        var designCapacity = battery["DesignCapacity"];
                        var fullChargeCapacity = battery["FullChargeCapacity"];
                        var cycleCount = battery["CycleCount"];

                        int? design = designCapacity as int?;
                        int? fullCharge = fullChargeCapacity as int?;
                        int? cycles = cycleCount as int?;

                        Console.WriteLine($"Name: {name}");
                        Console.WriteLine($"Manufacturer: {manufacturer}");
                        Console.WriteLine($"Status Code: {status}");
                        Console.WriteLine($"Cycle Count: {(cycles.HasValue ? cycles.Value.ToString() : "Not available")}");
                        Console.WriteLine($"Design Capacity: {(design.HasValue ? design + " mWh" : "Not available")}");
                        Console.WriteLine($"Full Charge Capacity: {(fullCharge.HasValue ? fullCharge + " mWh" : "Not available")}");

                        if (design.HasValue && fullCharge.HasValue && design.Value > 0)
                        {
                            double health = ((double)fullCharge.Value / design.Value) * 100;
                            Console.WriteLine($"Battery Health: {health:F2}%");
                        }

                        Console.WriteLine("\n💡 Battery Care Tips:");
                        Console.WriteLine("- Avoid keeping your laptop plugged in 24/7.");
                        Console.WriteLine("- Try to keep your battery between 20% and 80%.");
                        Console.WriteLine("- Avoid exposing your laptop to extreme heat.");
                        Console.WriteLine("- Calibrate your battery once every few months.");
                        Console.WriteLine("- Keep software and drivers up to date.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error retrieving battery info: {ex.Message}");
            }
        }
    }
}
