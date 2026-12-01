
using System;

// This is the base Contractor class for our group project.
// It stores the basic information that every contractor
// and subcontractor will have.
public class Contractor
{
    // These private fields store the contractor's information.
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

    // Constructor that accepts the contractor's information.
    public Contractor(string name, string number, DateTime startDate)
    {
        contractorName = name;
        contractorNumber = number;
        contractorStartDate = startDate;
    }

    // Getter for the contractor's name.
    public string GetContractorName()
    {
        return contractorName;
    }

    // Setter for the contractor's name.
    public void SetContractorName(string name)
    {
        contractorName = name;
    }

    // Getter for the contractor's number.
    public string GetContractorNumber()
    {
        return contractorNumber;
    }

    // Setter for the contractor's number.
    public void SetContractorNumber(string number)
    {
        contractorNumber = number;
    }

    // Getter for the contractor's start date.
    public DateTime GetContractorStartDate()
    {
        return contractorStartDate;
    }

    // Setter for the contractor's start date.
    public void SetContractorStartDate(DateTime startDate)
    {
        contractorStartDate = startDate;
    }
}

// Member 3: Main Program Logic and Control Structures.
class Program
{
    static void Main(string[] args)
    {
        string answer = "yes";

        // Loop allows the user to enter multiple subcontractors.
        while (answer.ToLower() == "yes")
        {
            Console.WriteLine("Enter Subcontractor Information");

            Console.Write("Enter contractor name: ");
            string name = Console.ReadLine();

            Console.Write("Enter contractor number: ");
            string number = Console.ReadLine();

            Console.Write("Enter contractor start date (MM/DD/YYYY): ");
            DateTime startDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Enter shift (1 = Day, 2 = Night): ");
            int shift = int.Parse(Console.ReadLine());

            Console.Write("Enter hourly pay rate: ");
            double hourlyRate = double.Parse(Console.ReadLine());

            // Create a Subcontractor object using the information entered.
            Subcontractor worker = new Subcontractor(
                name, number, startDate, shift, hourlyRate);

            // Display the subcontractor's information.
            Console.WriteLine("\nSubcontractor Information");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Contractor Number: " + number);
            Console.WriteLine("Start Date: " + startDate.ToShortDateString());
            Console.WriteLine("Shift: " + (shift == 1 ? "Day" : "Night"));
            Console.WriteLine("Hourly Pay: $" + worker.CalculatePay());

            // Ask whether the user wants to enter another subcontractor.
            Console.Write("\nWould you like to enter another subcontractor? (yes/no): ");
            answer = Console.ReadLine();

            Console.WriteLine();
        }

        Console.WriteLine("Program ended. Thank you!");
    }
}
