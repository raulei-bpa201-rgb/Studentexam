using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6noyabr
{
    public class Student
    {
        public int No;

        public string FullName {  get; set; }
        public List<string> Exams = new List<string>();

        public Dictionary<string,decimal> dictionary = new Dictionary<string,decimal>();

        public void AddExam(string exam,decimal point)
        {
            this.Exams.Add(exam);
            this.dictionary.Add(exam , point);
        }

        public decimal GetExamResult(string exam)
        {
            return dictionary[exam];
        }

        public decimal GetExamAvg()
        {
            decimal s = 0; 
            foreach(var exam in dictionary)
            {
                s += exam.Value;
            } 
            return s/Exams.Count;
        }

    }
}
