using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance_management_system
{
    public class Student
    {
        public int Id;
        public string FullName = string.Empty;
        public int Score;

        public string GetGrade()
        {
            if (Score >= 80 && Score <= 100) return "A";
            if (Score >= 70 && Score <= 79) return "B";
            if (Score >= 60 && Score <= 69) return "C";
            if (Score >= 50 && Score <= 59) return "D";
            return "F";
        }
    }

    public class InvalidScoreFormatException : Exception
    { public InvalidScoreFormatException(string msg) : base(msg) { } }

    public class MissingFieldException : Exception
    { public MissingFieldException(string msg) : base(msg) { } }

}
