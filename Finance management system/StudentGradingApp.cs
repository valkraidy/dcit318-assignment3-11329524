using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance_management_system
{
    public class StudentGradingApp
    {
        public void Run()
        {
            Console.WriteLine("\n==== QUESTION 4: Student Grading (File I/O) ====");
            var input = "students_input.txt";
            var output = "students_report.txt";

            
            File.WriteAllLines(input, new[]
            {
                "101, Val kraidy, 84",
                "102, Esi Mansah, 73",
                "103, Ekuah  Adutwum, 48"
            });

            try
            {
                var proc = new StudentResultProcessor();
                var students = proc.ReadStudentsFromFile(input);
                proc.WriteReportToFile(students, output);
                Console.WriteLine($"Wrote report: {Path.GetFullPath(output)}");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("File not found: " + ex.Message);
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine("Invalid score format: " + ex.Message);
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine("Missing field: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }
        }
    }
}
