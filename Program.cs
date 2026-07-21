using System;
using System.Collections.Generic;

namespace VehicleManager
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create the fleet list
            List<Vehicle> fleet = new List<Vehicle>();

            fleet.Add(new Vehicle("Toyota", "Corolla", 2010));
            fleet.Add(new Vehicle("BMW", "3 Series", 2019));
            fleet.Add(new Vehicle("Ford", "Ranger", 2014));

            // Bonus vehicle
            fleet.Add(new Vehicle("Volkswagen", "Polo", 2022));

            int vehicleNumber = 1;
            int inspectionCount = 0;

            Console.WriteLine("========================================");
            Console.WriteLine("    VEHICLE MANAGEMENT SYSTEM");
            Console.WriteLine("========================================");

            foreach (Vehicle v in fleet)
            {
                int age = v.CalculateAge(2026);
                string status = "";

                if (age > 10)
                {
                    status = "   *** REQUIRES INSPECTION ***";
                    inspectionCount++;
                }

                string category = v.GetCategory(2026);

                Console.WriteLine($"[{vehicleNumber}] {v.Make} {v.Model} ({v.Year}) — Age: {age} yrs — {category}{status}");

                vehicleNumber++;
            }

            Console.WriteLine("========================================");
            Console.WriteLine($"Total vehicles: {fleet.Count}");
            Console.WriteLine($"Vehicles requiring inspection: {inspectionCount}");
            Console.WriteLine("========================================");
        }
    }

    // Vehicle class
    public class Vehicle
    {
        // Public fields
        public string Make;
        public string Model;
        public int Year;

        // Constructor
        public Vehicle(string make, string model, int year)
        {
            Make = make;
            Model = model;
            Year = year;
        }

        // Calculate vehicle age
        public int CalculateAge(int currentYear)
        {
            return currentYear - Year;
        }

        // Bonus: Categorise vehicle using a switch expression
        public string GetCategory(int currentYear)
        {
            int age = CalculateAge(currentYear);

            return age switch
            {
                <= 5 => "New",
                <= 10 => "Good",
                _ => "Old — Requires Inspection"
            };
        }
    }
}
