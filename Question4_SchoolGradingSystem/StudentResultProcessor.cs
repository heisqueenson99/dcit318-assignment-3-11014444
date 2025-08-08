using System;
using System.Collections.Generic;
using System.IO;

public class StudentResultProcessor
{
    public List<Student> ReadStudentsFromFile(string inputFilePath)
    {
        var students = new List<Student>();

        using (var reader = new StreamReader(inputFilePath))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                var parts = line.Split(',');

                if (parts.Length != 3)
                {
                    throw new MissingFieldException($"Missing data in line: {line}");
                }

                int id;
                if (!int.TryParse(parts[0], out id))
                {
                    throw new Exception($"Invalid ID format in line: {line}");
                }

                string fullName = parts[1].Trim();

                int score;
                if (!int.TryParse(parts[2], out score))
                {
                    throw new InvalidScoreFormatException($"Invalid score format in line: {line}");
                }

                students.Add(new Student(id, fullName, score));
            }
        }

        return students;
    }

    public void WriteReportToFile(List<Student> students, string outputFilePath)
    {
        using (var writer = new StreamWriter(outputFilePath))
        {
            foreach (var student in students)
            {
                writer.WriteLine(student.ToString());
            }
        }
    }
}
