using Examination_System.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System.Models
{
    internal class McqQuestions : Questions
    {
        public McqQuestions(string body, int mark) : base("MCQ Questions ", body, mark)
        {
        }

        public McqQuestions()
        {
            HeaderOfQuestion = "MCQ Questions";
            AnswersList = new Answers[4];
        }

        public override Questions AddQuestion()
        {
            Helper.PrintTitle(HeaderOfQuestion!);

            Helper.PrintInfo("Enter Body Of Question: ");
            BodyOfQuestion = Console.ReadLine() ?? "";

            Helper.PrintInfo("Enter Question Mark: ");
            bool isMark = int.TryParse(Console.ReadLine(), out int mark);

            Helper.PrintChoicesSection("Choices Of Question");
            AnswersList = new Answers[4];
            for (int j = 0; j < AnswersList.Length; j++)
            {
                int id = j + 1;
                Helper.PrintInfo($"Enter Choice Number {id}: ");
                string answerText = Console.ReadLine() ?? "";
                AnswersList[j] = new Answers { AnswerId = id, AnswerText = answerText };
            }

            Helper.PrintInfo("Enter Id Of Correct Answer: ");
            bool isRight = int.TryParse(Console.ReadLine(), out int right);
            RightQuestions = AnswersList.FirstOrDefault(a => a.AnswerId == right) ?? AnswersList[0];

            Console.Clear();

            return new McqQuestions()
            {
                BodyOfQuestion = BodyOfQuestion,
                Mark = mark,
                AnswersList = AnswersList,
                RightQuestions = RightQuestions
            };
        }

        public override void ShowQuestions()
        {
            Helper.PrintTitle($"{BodyOfQuestion}  (Mark: {Mark})");
            foreach (var ans in AnswersList!)
                Helper.PrintInfo(ans.ToString());
        }
    }
}
