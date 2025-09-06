using Examination_System.Subjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System.Exams
{
    abstract class Exam
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Subject? Subject { get; set; }

        public Exam(int Time, int NumberOfQuestions)
        {
            this.Time = Time;
            this.NumberOfQuestions = NumberOfQuestions;
        }

        protected Exam()
        {
            
        }

        public abstract void ShowExam();
    }
}
