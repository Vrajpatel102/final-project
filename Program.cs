using System;
using System.Collections.Generic;

// Base class
class Contractor
{
    private string name;
    private int number;
    private string startDate;

    // Constructor
    public Contractor(string name, int number, string startDate)
    {
        this.name = name;
        this.number = number;
        this.startDate = startDate;
    }

    // Getters and Setters
    public string GetName()
    {
        return name;
    }

    public void SetName(string name)
    {
        this.name = name;
    }

    public int GetNumber()
    {
        return number;
    }

    public void SetNumber(int number)
    {
        this.number = number;
    }

    public string GetStartDate()
    {
        return startDate;
    }

    public void SetStartDate(string startDate)
    {
        this.startDate = startDate;
    }
}

// Derived class
class Subcontractor : Contractor
{
    private int shift; // 1 = day, 2 = night
    private double hourlyPayRate;

    // Constructor
    public Subcontractor(string name, int number, string startDate, int shift, double hourlyPayRate)
        : base(name, number, startDate)
    {
        this.shift = shift;
        this.hourlyPayRate = hourlyPayRate;
    }

    // Getters
    public int GetShift()
    {
        return shift;
    }

    public double GetHourlyPayRate()
    {
        return hourlyPayRate;
    }

    // Method to compute pay (returns float)
    public float CalculatePay(float hoursWorked)
    {
        float pay = (float)(hourlyPayRate * hoursWorked);

        // 3% increase for night shift
        if (shift == 2)
        {
            pay = pay + (pay * 0.03f);
        }

        return pay;
    }
}

// Main program
class Program
{
    static void Main(string[] args)
    {
        List<Subcontractor> subcontractors = new List<Subcontractor>();

        while (true)
        {
            Console.WriteLine("\n--- Enter Subcontractor Details ---");

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Start Date: ");
            string startDate = Console.ReadLine();

            Console.Write("Shift (1 = Day, 2 = Night): ");
            int shift = int.Parse(Console.ReadLine());

            Console.Write("Hourly Pay Rate: ");
            double rate = double.Parse(Console.ReadLine());

            Console.Write("Hours Worked: ");
            float hours = float.Parse(Console.ReadLine());

            Subcontractor sub = new Subcontractor(name, number, startDate, shift, rate);
            subcontractors.Add(sub);

            float pay = sub.CalculatePay(hours);

            Console.WriteLine("\n--- Subcontractor Info ---");
            Console.WriteLine("Name: " + sub.GetName());
            Console.WriteLine("Number: " + sub.GetNumber());
            Console.WriteLine("Start Date: " + sub.GetStartDate());
            Console.WriteLine("Shift: " + (shift == 1 ? "Day" : "Night"));
            Console.WriteLine("Total Pay: $" + pay);

            Console.Write("\nAdd another subcontractor? (y/n): ");
            string choice = Console.ReadLine();

            if (choice.ToLower() != "y")
                break;
        }

        Console.WriteLine("\nProgram Ended.");
    }
}
