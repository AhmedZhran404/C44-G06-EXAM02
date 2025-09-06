using Examination_System.Helpers;
using Examination_System.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System.Exams
{
    class PracticalExam : Exam
    {
        public List<Questions> ExamQuestions { get; set; }

        public PracticalExam(int Time, int NumberOfQuestions) : base(Time, NumberOfQuestions)
        {
            ExamQuestions = new List<Questions>();

        }

        public PracticalExam()
        {
            ExamQuestions = new List<Questions>();
        }

        public override void ShowExam()
        {
            Helper.PrintStarting("Start Practical Exam");
            Console.WriteLine($"Subject     : {Subject?.Name} (ID: {Subject?.Id})");
            Console.WriteLine($"Exam Type   : Final Exam");
            Console.WriteLine($"Allowed Time: {Time} minutes");
            Console.WriteLine($"Total Questions: {ExamQuestions.Count}");
            Console.WriteLine(new string('=', 50));

            Console.WriteLine("Press ENTER to start the exam...");
            Console.ReadLine();

            try { Console.Clear(); } catch { }

            var stopWatct = new Stopwatch();
            stopWatct.Start();

            var results = new List<(string Body, Answers? userAnswer, Answers rightAnswer, int grade, bool isAnswered)>();
            int grantedGrade = 0;
            int totalGrade = ExamQuestions.Sum(q => q.Mark);
            int counter = 1;

            foreach (var question in ExamQuestions)
            {

                if (stopWatct.Elapsed.TotalMinutes >= Time)
                {
                    results.Add((question.BodyOfQuestion ?? "Null", null, question.RightQuestions!, 0, false));
                    continue;
                }

                Helper.PrintTitle($"Q{counter++}) {question.HeaderOfQuestion}" ?? "Question");
                Helper.PrintInfo($"{question.BodyOfQuestion}  (Mark: {question.Mark})" ?? "No Body");

                foreach (var answer in question?.AnswersList!)
                {
                    Helper.PrintInfo($"{answer.AnswerId}) {answer.AnswerText}");
                }

                Console.Write("\n Choose The Id Of Correct Answer: ");
                bool isValidId = int.TryParse(Console.ReadLine(), out int id);

                if (isValidId && id > 0 && id <= question.AnswersList?.Length)
                {
                    var userAnswer = question.AnswersList[id - 1];
                    var rightAnswer = question.RightQuestions;
                    bool isCorrect = userAnswer.AnswerId.Equals(rightAnswer?.AnswerId ?? 0);
                    int grade = isCorrect ? question.Mark : 0;

                    results.Add((question?.BodyOfQuestion ?? "Null", userAnswer, question?.RightQuestions!, grade, true));
                    grantedGrade += grade;
                }
                else
                {
                    Helper.PrintError("Invalid choice, skipping this question.");
                }

                Console.WriteLine(new string('-', 40));
            }

            stopWatct.Stop();

            Console.Clear();
            Console.WriteLine("\x1b[3J");

            ShowResult(results, grantedGrade, totalGrade, stopWatct.Elapsed);

        }

        private void ShowResult(List<(string body, Answers? userAnswer, Answers rightAnswer, int grade, bool isAnswered)>
            results, int grantedGrade, int totalGrade, TimeSpan duration)
        {

            Helper.PrintTitle("Practical Exam Results\n");

            int counter = 1;
            foreach (var result in results)
            {
                Helper.PrintInfo($"Q{counter++}: {result.body}");

                if (!result.isAnswered)
                {
                    Console.WriteLine(" Your Answer   : Time is over / Not Answered");
                }
                else
                {
                    Console.WriteLine($" Your Answer   : {result.userAnswer!.AnswerId}) {result.userAnswer.AnswerText}");
                }

                Console.WriteLine($"  Correct Answer: {result.rightAnswer.AnswerId}) {result.rightAnswer.AnswerText}");

                Console.WriteLine($"  Mark Awarded : {result.grade}\n");
            }

            if (grantedGrade > totalGrade / 2)
                Helper.PrintSuccess(" Well Done! You Passed ");
            else
                Helper.PrintError(" You Failed, Try Again ");

            Helper.PrintTitle($"Total Grade: {grantedGrade}/{totalGrade}");
            Console.WriteLine("=========================\n");
        }

    }
}
