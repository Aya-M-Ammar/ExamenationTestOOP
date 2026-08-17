using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenationTest
{
    internal abstract class Exam
    {
        #region Properties
        public int Time { get; set; }

        public int NumberQuestions { get; set; }

        public Question[] Questions { get; set; } = null!;
        #endregion
        #region Method Virtual to Create And Show Exam

        public virtual void ShowExam()
        {
        }
        public virtual void CreateExam(int numberQuestion, int typeExam)
        {

            //set number Question in Array
            NumberQuestions = numberQuestion;

            Questions = new Question[numberQuestion];


            for (int i = 0; i < numberQuestion; i++)
            { //set Answer Question in Array as final mcq or practical
                int numAnswer = 4;
                Questions[i] = new Question(4);
                if (typeExam == 2) //Exam Is Final Exam 
                {
                    Console.WriteLine("Choose Question Type 1 MCQ | 2 True / False");
                    int typequestion;
                    do
                    {
                        int.TryParse(Console.ReadLine(), out typequestion);

                    } while (typequestion != 1 && typequestion != 2);
                    //set Answer Question in Array 2 as True / False

                    if (typequestion == 2)
                    {
                        Questions[i] = new Question(2);
                        numAnswer = 2;
                    }


                }

                Console.WriteLine($"Enter Question {i + 1}");




                string body;
                // Enter Question Body & validation for question body
                do
                {
                    body = Console.ReadLine()!;
                }
                while (string.IsNullOrWhiteSpace(body));

                Questions[i].Body = body;

                // Enter Question Mark & validation for question mark
                bool parsed;

                do
                {
                    Console.WriteLine("Enter Question Mark");

                    parsed = int.TryParse(Console.ReadLine(), out int mark);

                    if (parsed)
                        Questions[i].Mark = mark;

                } while (!parsed);

                // Enter Question Answers & validation for question answers
                if (numAnswer == 4)
                {
                    for (int j = 0; j < numAnswer; j++)
                    {
                        string ans;

                        do
                        {
                            Console.WriteLine($"Enter Answer {j + 1}");

                            ans = Console.ReadLine()!;
                        }
                        while (string.IsNullOrWhiteSpace(ans));

                        Questions[i].Answers[j].AnswerText = ans;
                    }
                }
                else
                {
                    Questions[i].Answers[0].AnswerText = "True";
                    Questions[i].Answers[1].AnswerText = "False";

                }

                bool valid;

                do
                {
                    if (numAnswer == 2)
                    {
                        Console.WriteLine("Enter Right Answer Id 1 True | 2 False");

                    }
                    else
                    {
                        Console.WriteLine("Enter Right Answer Id (1-4)");
                    }
                    valid = int.TryParse(Console.ReadLine(), out int id);

                    if (valid && id >= 1 && id <= 4)
                        Questions[i].RightAnswerId = id;
                    else
                        valid = false;

                } while (!valid);
            }
        }



    }

    #endregion


}


