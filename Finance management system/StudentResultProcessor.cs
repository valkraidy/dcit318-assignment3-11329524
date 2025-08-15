using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance_management_system
{
    public class StudentResultProcessor
    {
        public List<Student> ReadStudentsFromFile(string inputFilePath)
        {
            var result = new List<Student>();
            using var sr = new StreamReader(inputFilePath);
            string? line;
            int lineNo = 0;
            while ((line = sr.ReadLine()) != null)
            {
                lineNo++;
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(',');
                if (parts.Length < 3)
                    throw new MissingFieldException($"Line {lineNo}: Expected 3 fields, found {parts.Length}.");

                try
                {
                    var id = int.Parse(parts[0].Trim());
                    var name = parts[1].Trim();
                    var score = int.Parse(parts[2].Trim());

                    result.Add(new Student { Id = id, FullName = name, Score = score });
                }
                catch (FormatException)
                {
                    throw new InvalidScoreFormatException($"Line {lineNo}: Invalid numeric format for Id or Score.");
                }
            }
            return result;
        }

        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using var sw = new StreamWriter(outputFilePath);
            foreach (var s in students)
            {
                sw.WriteLine($"{s.FullName} (ID: {s.Id}): Score = {s.Score}, Grade = {s.GetGrade()}");
            }
        }
    }
}
