using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            var processor = new StudentResultProcessor();

            // Read students from file
            var students = processor.ReadStudentsFromFile("students.txt");

            // Write results to report file
            processor.WriteReportToFile(students, "report.txt");

            Console.WriteLine("Report generated successfully! Check report.txt");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Error: The input file was not found.");
        }
        catch (InvalidScoreFormatException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (MissingFieldException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}
