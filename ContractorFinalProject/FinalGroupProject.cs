using System;
using System.Globalization;

// Base class for information that every contractor has, regardless of the
// specific kind of work they perform. Subcontractor inherits these details.
public class Contractor
{
    // Keep the fields private so other code must use the methods below.
    // This lets the class validate values before storing them.
    private string contractorName = string.Empty;
    private string contractorNumber = string.Empty;
    private DateTime contractorStartDate;

    // The default constructor gives each field a predictable initial value.
    // The name and number are blank until supplied; the start date defaults
    // to the current date.
    public Contractor()
    {
        contractorName = string.Empty;
        contractorNumber = string.Empty;
        contractorStartDate = DateTime.Today;
    }

    // Initialize all contractor details at the time the object is created.
    // The setters are used for the name and number so constructor input follows
    // the same validation rules as values changed later.
    public Contractor(string name, string number, DateTime startDate)
    {
        SetContractorName(name);
        SetContractorNumber(number);
        contractorStartDate = startDate;
    }

    public string GetContractorName()
    {
        // Return the stored name without exposing the private field itself.
        return contractorName;
    }

    public void SetContractorName(string name)
    {
        // Reject null, empty, or whitespace-only names so the object always
        // has a meaningful value once this setter is called.
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Contractor name cannot be blank.", nameof(name));
        }

        // Remove accidental spaces at the beginning and end of the name.
        contractorName = name.Trim();
    }

    public string GetContractorNumber()
    {
        // Return the stored identifier through a public method.
        return contractorNumber;
    }

    public void SetContractorNumber(string number)
    {
        // A contractor number is required, so do not store an empty value.
        if (string.IsNullOrWhiteSpace(number))
        {
            throw new ArgumentException("Contractor number cannot be blank.", nameof(number));
        }

        // Trimming prevents leading or trailing spaces from becoming part of
        // the contractor's identifier.
        contractorNumber = number.Trim();
    }

    public DateTime GetContractorStartDate()
    {
        // Return the date on which the contractor's work begins.
        return contractorStartDate;
    }

    public void SetContractorStartDate(DateTime startDate)
    {
        // DateTime values are already valid date/time values, so no additional
        // string parsing or validation is needed here.
        contractorStartDate = startDate;
    }
}

// A subcontractor is a contractor with additional shift and pay information.
// Inheriting from Contractor avoids storing a second copy of the shared fields.
public class Subcontractor : Contractor
{
    // Use named constants instead of unexplained numbers wherever shifts are
    // compared or displayed.
    public const int DayShift = 1;
    public const int NightShift = 2;

    // The differential is a percentage (3%), not an extra three cents per hour.
    // Multiplying base night-shift pay by 1 + 0.03 adds that percentage.
    private const double NightDifferential = 0.03;

    private int shift;
    private double hourlyPayRate;

    // Provide valid defaults so a default-constructed subcontractor starts on
    // day shift and has a nonnegative hourly rate.
    public Subcontractor() : base()
    {
        shift = DayShift;
        hourlyPayRate = 0.0;
    }

    // Initialize inherited contractor details first, then validate the
    // subcontractor-specific shift and hourly rate.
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
        // Return the shift as its numeric value: 1 for day or 2 for night.
        return shift;
    }

    public void SetShift(int newShift)
    {
        // Only the two supported shift values are accepted. Throwing here
        // prevents invalid shifts from silently being treated as night shift.
        if (newShift != DayShift && newShift != NightShift)
        {
            throw new ArgumentOutOfRangeException(
                nameof(newShift),
                "Shift must be 1 (day) or 2 (night).");
        }

        // Store the shift only after it has passed validation.
        shift = newShift;
    }

    public double GetHourlyPayRate()
    {
        // Return the hourly rate using the double type required by the
        // assignment.
        return hourlyPayRate;
    }

    public void SetHourlyPayRate(double newRate)
    {
        // Negative hourly pay is not meaningful for this program. Zero is
        // allowed, for example when a rate has not yet been entered.
        // NaN and infinity are also rejected because they are not usable rates.
        if (double.IsNaN(newRate) || double.IsInfinity(newRate) || newRate < 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(newRate),
                "Hourly pay rate cannot be negative.");
        }

        // Store the rate after validation. The assignment specifies double;
        // for real financial software, decimal would usually be preferable.
        hourlyPayRate = newRate;
    }

    // Calculate gross pay for the supplied hours. Day shift receives the base
    // amount (hours * rate). Night shift receives 3% extra on that amount:
    // (hours * rate) * 1.03. Hours are passed in because they can differ for
    // each work period and are not permanent contractor information. The
    // assignment specifies a float return value, so the double calculation is
    // converted only after checking that the result is representable as float.
    public float CalculatePay(double hoursWorked)
    {
        // Reject negative hours instead of returning a negative paycheck.
        if (double.IsNaN(hoursWorked) ||
            double.IsInfinity(hoursWorked) ||
            hoursWorked < 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(hoursWorked),
                "Hours worked cannot be negative.");
        }

        // First calculate regular gross wages before applying any differential.
        double pay = hoursWorked * hourlyPayRate;

        if (shift == NightShift)
        {
            // For example, $200 in base wages becomes $206 after a 3% increase.
            pay *= 1.0 + NightDifferential;
        }

        // A very large valid double value can overflow when converted to float.
        // Report that explicitly instead of returning infinity as a paycheck.
        if (double.IsNaN(pay) || double.IsInfinity(pay) || pay > float.MaxValue)
        {
            throw new OverflowException("Calculated pay cannot be represented as a float.");
        }

        return (float)pay;
    }
}

// Handles console input/output. This class gathers values, creates a
// Subcontractor, and displays the resulting information and calculated pay.
internal class Program
{
    private static void Main()
    {
        try
        {
            // A do/while loop runs the entry workflow at least once. After each
            // result is displayed, ReadYesNo decides whether to repeat it.
            do
            {
                Subcontractor worker = ReadSubcontractor(out double hoursWorked);
                DisplaySubcontractor(worker, hoursWorked);
            }
            while (ReadYesNo("\nWould you like to enter another subcontractor? (yes/no): "));
        }
        catch (EndOfStreamException)
        {
            // Console.ReadLine returns null when input closes (for example,
            // Ctrl+Z in a terminal). The input helper converts that condition
            // into this exception so the application can stop cleanly.
            Console.WriteLine("\nInput ended. Exiting.");
        }

        // This message is printed after normal completion or end-of-input.
        Console.WriteLine("Program ended. Thank you!");
    }

    private static Subcontractor ReadSubcontractor(out double hoursWorked)
    {
        // Collect each required value using a helper that validates it and
        // repeats the prompt when the user's input is not acceptable.
        Console.WriteLine("\nEnter Subcontractor Information");

        string name = ReadRequiredText("Enter contractor name: ");
        string number = ReadRequiredText("Enter contractor number: ");
        DateTime startDate = ReadStartDate();
        int shift = ReadShift();
        double hourlyRate = ReadNonNegativeDouble("Enter hourly pay rate: ");
        hoursWorked = ReadNonNegativeDouble("Enter hours worked: ");

        // Hours worked are returned separately because they describe this
        // calculation, not a permanent property of the subcontractor.
        // The constructor validates shift and rate again so callers other than
        // this console interface receive the same protections.
        Subcontractor worker = new Subcontractor(
            name, number, startDate, shift, hourlyRate);

        return worker;
    }

    private static void DisplaySubcontractor(Subcontractor worker, double hoursWorked)
    {
        // Use the getters to retrieve stored data and format monetary values
        // as currency with two decimal places for display.
        Console.WriteLine("\nSubcontractor Information");
        Console.WriteLine("Name: " + worker.GetContractorName());
        Console.WriteLine("Contractor Number: " + worker.GetContractorNumber());
        Console.WriteLine(
            "Start Date: " +
            worker.GetContractorStartDate().ToString("d", CultureInfo.CurrentCulture));
        Console.WriteLine("Shift: " +
            (worker.GetShift() == Subcontractor.DayShift ? "Day" : "Night"));
        Console.WriteLine("Hourly Pay Rate: " +
            worker.GetHourlyPayRate().ToString("C2", CultureInfo.CurrentCulture));
        // Display hours without forcing unnecessary trailing zeroes.
        Console.WriteLine("Hours Worked: " +
            hoursWorked.ToString("0.##", CultureInfo.CurrentCulture));
        // CalculatePay applies the night differential based on the shift that
        // was validated and stored in the subcontractor object.
        Console.WriteLine("Total Pay: " +
            worker.CalculatePay(hoursWorked).ToString("C2", CultureInfo.CurrentCulture));
    }

    private static string ReadRequiredText(string prompt)
    {
        // Keep asking until the user enters at least one non-whitespace
        // character. Returning a trimmed string avoids storing extra spaces.
        while (true)
        {
            Console.Write(prompt);
            string input = ReadLineOrThrow().Trim();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            Console.WriteLine("Please enter a value; it cannot be blank.");
        }
    }

    private static DateTime ReadStartDate()
    {
        // This is the exact format shown in the prompt: two-digit month,
        // two-digit day, and four-digit year.
        const string dateFormat = "MM/dd/yyyy";

        while (true)
        {
            Console.Write("Enter contractor start date (MM/DD/YYYY): ");
            string input = ReadLineOrThrow();

            // TryParseExact returns false for invalid dates rather than
            // throwing an exception. InvariantCulture makes the slash-based
            // input format consistent on computers with different formats.
            if (DateTime.TryParseExact(
                input,
                dateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime startDate))
            {
                return startDate;
            }

            Console.WriteLine("Enter a valid date in MM/DD/YYYY format.");
        }
    }

    private static int ReadShift()
    {
        // Parsing checks that the input is an integer; the second check limits
        // it to one of the two shift values supported by Subcontractor.
        while (true)
        {
            Console.Write("Enter shift (1 = Day, 2 = Night): ");
            string input = ReadLineOrThrow();

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out int shift) &&
                (shift == Subcontractor.DayShift || shift == Subcontractor.NightShift))
            {
                return shift;
            }

            Console.WriteLine("Enter 1 for day shift or 2 for night shift.");
        }
    }

    private static double ReadNonNegativeDouble(string prompt)
    {
        // This helper is used for both hourly rate and hours worked. It accepts
        // a double value and repeats until parsing succeeds and the value is
        // finite and zero or greater.
        while (true)
        {
            Console.Write(prompt);
            string input = ReadLineOrThrow();

            // Allow surrounding whitespace, an optional leading sign, and the
            // decimal separator. Thousands separators are excluded;
            // for example, a mistyped comma should not turn "1,5" into "15".
            const NumberStyles styles =
                NumberStyles.AllowLeadingWhite |
                NumberStyles.AllowTrailingWhite |
                NumberStyles.AllowLeadingSign |
                NumberStyles.AllowDecimalPoint;

            if (double.TryParse(
                input,
                styles,
                CultureInfo.CurrentCulture,
                out double value) &&
                !double.IsNaN(value) &&
                !double.IsInfinity(value) &&
                value >= 0.0)
            {
                return value;
            }

            Console.WriteLine("Enter a finite number that is zero or greater.");
        }
    }

    private static bool ReadYesNo(string prompt)
    {
        // Return true for yes and false for no. Any other response is not
        // treated as a default; the program asks again for an explicit answer.
        while (true)
        {
            Console.Write(prompt);
            string answer = ReadLineOrThrow().Trim();

            // Ignore letter casing so YES, Yes, and yes all work.
            if (answer.Equals("yes", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (answer.Equals("no", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            Console.WriteLine("Please enter yes or no.");
        }
    }

    private static string ReadLineOrThrow()
    {
        // Most input helpers expect a real string. Convert the null returned
        // by ReadLine at end-of-input for Main to handle
        // rather than parsing null or looping forever.
        return Console.ReadLine() ?? throw new EndOfStreamException();
    }
}
