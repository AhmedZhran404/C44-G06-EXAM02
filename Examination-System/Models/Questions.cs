using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System.Models
{
    abstract class Questions : IComparable<Questions>
    {

        #region Property

        public string? HeaderOfQuestion { get; set; }
        public string? BodyOfQuestion { get; set; }
        public int Mark { get; set; }
        public Answers[]? AnswersList { get; set; }
        public Answers? RightQuestions { get; set; }

        #endregion

        #region Constructor
        public Questions(string? headerOfQuestion, string? bodyOfQuestion, int mark)
        {
            HeaderOfQuestion = headerOfQuestion;
            BodyOfQuestion = bodyOfQuestion;
            Mark = mark;
        }

        public Questions() { }

        #endregion

        #region Methods

        public override string ToString() 
            => $" HeaderOfQuestion : {HeaderOfQuestion} ,BodyOfQuestion : {BodyOfQuestion} , Mark : {Mark} ";

        public abstract Questions AddQuestion();
        
        public abstract void ShowQuestions();

        public int CompareTo(Questions? other)
        {
            if (other == null) return 1 ;
            return this.Mark.CompareTo(other.Mark);
        }

        #endregion
    }
}
