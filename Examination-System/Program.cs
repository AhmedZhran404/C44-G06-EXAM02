using Examination_System.Exams;
using Examination_System.Helpers;
using Examination_System.Models;
using Examination_System.Subjects;

namespace Examination_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Helper.PrintTitle("Enter Subject Of Exam");
            string subjectName = Console.ReadLine() ?? "UnKnown Subject";

            Helper.PrintTitle("Enter Subject Id");
            int subjectId;
            while (!int.TryParse(Console.ReadLine(), out subjectId) || subjectId <= 0)
            {
                Helper.PrintError(description: "Invalid Subject Id , PLease Enter Again");
            }


            Helper.PrintTitle("Please Enter The Type Of Exam ( 1 For Practical | 2 For Final )");
            string typeOfExam = Console.ReadLine() ?? "";

            Helper.PrintInfo("Please Enter The Time For The Exam (1 : 120 minutes): ");
            int time;
            while (!int.TryParse(Console.ReadLine(), out time) || time < 1 || time > 120)
            {
                Helper.PrintError(description: "Invalid Exam Time , PLease Enter Again Must Be ( 1 M : 120 M)");
            }

            if (typeOfExam == "2")
            {
                Helper.PrintInfo("Enter Number Of Questions: ");
                int noOfQuestions;
                while (!int.TryParse(Console.ReadLine(), out noOfQuestions) || noOfQuestions <= 0)
                {
                    Helper.PrintError("Invalid number of questions. Please enter again:");
                }

                Console.Clear();
                FinalExam finalExam = new FinalExam(time, noOfQuestions);

                for (int i = 0; i < noOfQuestions; i++)
                {
                    Helper.PrintTitle($"Choose Type Of Question {i + 1} ( 1 MCQ | 2 True | False )");
                    string typeOfQuestion = Console.ReadLine() ?? "";

                    if (typeOfQuestion == "1")
                    {
                        Questions mcq = new McqQuestions();
                        var q = mcq.AddQuestion();
                        finalExam.ExamQuestions.Add(q);
                    }
                    else if (typeOfQuestion == "2")
                    {
                        Questions tf = new TrueOrFalseQuestions();
                        var q = tf.AddQuestion();
                        finalExam.ExamQuestions.Add(q);
                    }
                    else
                    {
                        Helper.PrintError(" Invalid choice, skipping this question.");
                    }
                }

                Subject subject = new Subject(subjectId, subjectName, finalExam);
                subject.StratExam();
            }

            else if (typeOfExam == "1")
            {
                Helper.PrintInfo("Enter Number Of Questions: ");
                int noOfQuestions;
                while (!int.TryParse(Console.ReadLine(), out noOfQuestions) || noOfQuestions <= 0)
                {
                    Helper.PrintError(" Invalid number of questions. Please enter again:");
                }

                Console.Clear();
                PracticalExam practicalExam = new PracticalExam(time, noOfQuestions);

                for (int i = 0; i < noOfQuestions; i++)
                {
                    Helper.PrintTitle($"Adding Question {i + 1} (Only MCQ Allowed In Practical)");

                    Questions mcq = new McqQuestions();
                    var q = mcq.AddQuestion();
                    practicalExam.ExamQuestions.Add(q);
                }

                Subject subject = new Subject(subjectId, subjectName, practicalExam);
                subject.StratExam();
            }

            else
            {
                Helper.PrintError("Invalid exam type, please restart the program.");
            }
        }
    }
}
