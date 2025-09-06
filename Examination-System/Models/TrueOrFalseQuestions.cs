using Examination_System.Helpers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System.Models
{
    internal class TrueOrFalseQuestions : Questions
    {
        public TrueOrFalseQuestions(string body, int grade)
            : base("True | False Question", body, grade)
        {
        }

        public TrueOrFalseQuestions()
        {
            HeaderOfQuestion = "True | False Question";
            AnswersList = new Answers[2];
            AnswersList[0] = new Answers(1, "True");
            AnswersList[1] = new Answers(2, "False");
        }

        public override Questions AddQuestion()
        {
            Helper.PrintTitle(HeaderOfQuestion ?? "");

            Helper.PrintInfo("Enter Body Of Question: ");
            BodyOfQuestion = Console.ReadLine() ?? "";

            Helper.PrintInfo("Enter Mark Of Question: ");
            bool isMark = int.TryParse(Console.ReadLine(), out int mark);

            Helper.PrintInfo("Please Enter the Right Answer Id (1 For True | 2 For False): ");
            bool isRight = int.TryParse(Console.ReadLine(), out int right);
            RightQuestions = AnswersList?.FirstOrDefault(a => a.AnswerId == right) ?? AnswersList?[0];

            Console.Clear();

            return new TrueOrFalseQuestions()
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
