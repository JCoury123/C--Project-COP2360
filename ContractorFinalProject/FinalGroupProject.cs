
using System;

// MEMBER 1: Base Contractor class.
public class Contractor
{
    private string contractorName;
    private string contractorNumber;
    private DateTime contractorStartDate;

    // Default constructor.
    public Contractor()
    {
        contractorName = "";
        contractorNumber = "";
        contractorStartDate = DateTime.Today;
    }

    // Parameterized constructor.
    public Contractor(string name, string number, DateTime startDate)
    {
        contractorName = name;
        contractorNumber = number;
        contractorStartDate = startDate;
    }

    public string GetContractorName()
    {
        return contractorName;
    }

    public void SetContractorName(string name)
    {
        contractorName = name;
    }

    public string GetContractorNumber()
    {
        return contractorNumber;
    }

    public void SetContractorNumber(string number)
    {
        contractorNumber = number;
    }

    public DateTime GetContractorStartDate()
    {
        return contractorStartDate;
    }

    public void SetContractorStartDate(DateTime startDate)
    {
        contractorStartDate = startDate;
    }
}


// MEMBER 2: Derived Subcontractor class.
public class Subcontractor : Contractor
{
    public const int DayShift = 1;
    public const int NightShift = 2;

    private const double NightDifferential = 0.03;

    private int shift;
    private double hourlyPayRate;

    // Default constructor.
    public Subcontractor() : base()
    {
        shift = DayShift;
        hourlyPayRate = 0.0;
    }

    // Parameterized constructor.
    public Subcontractor(
        string name,
        string number,
        DateTime startDate,
        int shift,
        double hourlyPayRate)
        : base(name, number, startDate)
    {
        SetShift(shift);
        SetHourlyPayRate(hourlyPayRate);
    }

    public int GetShift()
    {
        return shift;
    }

    public void SetShift(int newShift)
    {
        if (newShift != DayShift && newShift != NightShift)
        {
            throw new ArgumentException(
                "Shift must be 1 (day) or 2 (night).",
                nameof(newShift));
        }

        shift = newShift;
    }

    public double GetHourlyPayRate()
    {
        return hourlyPayRate;
    }

    public void SetHourlyPayRate(double newRate)
    {
        if (newRate < 0)
        {
            throw new ArgumentException(
                "Hourly pay rate cannot be negative.",
                nameof(newRate));
        }

        hourlyPayRate = newRate;
    }

    // Calculates pay, including the 3% night shift differential.
    public float CalculatePay(double hoursWorked)
    {
        if (hoursWorked < 0)
        {
            throw new ArgumentException(
                "Hours worked cannot be negative.",
                nameof(hoursWorked));
        }

        double pay = hoursWorked * hourlyPayRate;

        if (shift == NightShift)
        {
            pay *= 1.0 + NightDifferential;
        }

        return (float)pay;
    }
}


// MEMBER 3: Main Program Logic and Control Structures.
class Program
{
    static void Main(string[] args)
    {
        string answer = "yes";

        // Loop allows the user to enter multiple subcontractors.
        while (answer.ToLower() == "yes")
        {
            Console.WriteLine("Enter Subcontractor Information");

            // Get contractor name.
            Console.Write("Enter contractor name: ");
            string name = Console.ReadLine();

            // Get contractor number.
            Console.Write("Enter contractor number: ");
            string number = Console.ReadLine();

            // Get contractor start date.
            Console.Write("Enter contractor start date (MM/DD/YYYY): ");
            DateTime startDate = DateTime.Parse(Console.ReadLine());

            // Get shift.
            Console.Write("Enter shift (1 = Day, 2 = Night): ");
            int shift = int.Parse(Console.ReadLine());

            // Get hourly pay rate.
            Console.Write("Enter hourly pay rate: ");
            double hourlyRate = double.Parse(Console.ReadLine());

            // Get hours worked.
            Console.Write("Enter hours worked: ");
            double hoursWorked = double.Parse(Console.ReadLine());

            // Create a new Subcontractor object.
            Subcontractor worker = new Subcontractor(
                name, number, startDate, shift, hourlyRate);

            // Display subcontractor information.
            Console.WriteLine("\nSubcontractor Information");
            Console.WriteLine("Name: " + worker.GetContractorName());
            Console.WriteLine("Contractor Number: " + worker.GetContractorNumber());
            Console.WriteLine("Start Date: " +
                worker.GetContractorStartDate().ToShortDateString());

            Console.WriteLine("Shift: " +
                (shift == 1 ? "Day" : "Night"));

            Console.WriteLine("Hourly Pay Rate: $" +
                worker.GetHourlyPayRate().ToString("F2"));

            // Calculate and display total pay.
            Console.WriteLine("Hours Worked: " + hoursWorked);
            Console.WriteLine("Total Pay: $" +
                worker.CalculatePay(hoursWorked).ToString("F2"));

            // Ask if the user wants to enter another subcontractor.
            Console.Write("\nWould you like to enter another subcontractor? (yes/no): ");
            answer = Console.ReadLine();

            Console.WriteLine();
        }

        Console.WriteLine("Program ended. Thank you!");
    }
}
