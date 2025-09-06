using Examination_System.Exams;
using Examination_System.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System.Subjects
{
    internal class Subject
    {

        public int Id { get; set; }
        public string? Name { get; set; }
        public Exam? Exam { get; set; }
        public Subject(int id, string? name, Exam? exam)
        {
            Id = id;
            Name = name;
            Exam = exam;
            exam!.Subject = this;

        }

        public void StratExam()
        {
            Exam!.ShowExam();
        }
    }
}
