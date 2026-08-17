using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenationTest
{
    internal class Question
    {
        #region Properties
        public string Body { get; set; } = string.Empty;
        public int Mark { get; set; }

        public Answer[] Answers { get; set; }

        public int RightAnswerId { get; set; }

        public int UserAnswerId { get; set; }
        #endregion

        #region Constructor to Enter Answer
        //Answer Can 2 in True / False Question and 4 in MCQ Question
        public Question(int answersNumber)
        {
            Answers = new Answer[answersNumber];

            for (int i = 0; i < answersNumber; i++)
            {
                Answers[i] = new Answer();
                Answers[i].AnswerId = i + 1;
            }
        }
        #endregion

    }
}
