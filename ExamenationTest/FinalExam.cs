using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenationTest
{
    internal class FinalExam : Exam
    {

        public FinalExam(int Number)
        {
            NumberQuestions = Number;
        }
        int final = 2; //Exam Is Final Exam
        public override void CreateExam(int numberQuestion, int typeExam)
        {
            base.CreateExam(numberQuestion, final);
        }
        public override void ShowExam()
        {
            Console.WriteLine("Start Exam ? Y | N");

            char start = char.Parse(Console.ReadLine()!);

            if (start == 'Y' || start == 'y')
            {
                int total = 0;

                for (int i = 0; i < NumberQuestions; i++)
                {
                    Console.WriteLine($"\nQuestion {i + 1}");
                    Console.WriteLine(Questions[i].Body);

                    if (Questions[i].Answers.Length == 4)
                    {
                        for (int j = 0; j < Questions[i].Answers.Length; j++)
                        {
                            Console.WriteLine($"{Questions[i].Answers[j].AnswerId} - {Questions[i].Answers[j].AnswerText}");

                        }
                    }
                    else
                    {
                        Console.WriteLine($"{Questions[i].Answers[0].AnswerId} - {Questions[i].Answers[0].AnswerText}");
                        Console.WriteLine($"{Questions[i].Answers[1].AnswerId} - {Questions[i].Answers[1].AnswerText}");



                    }

                    bool valid;

                    do
                    {
                        Console.WriteLine("Enter Your Answer Id");

                        valid = int.TryParse(Console.ReadLine(), out int userAns);

                        if (valid && userAns >= 1 && userAns <= 4)
                        {
                            Questions[i].UserAnswerId = userAns;

                            if (userAns == Questions[i].RightAnswerId)
                                total += Questions[i].Mark;
                        }
                        else
                            valid = false;

                    } while (!valid);
                }

                Console.Clear();
                Console.WriteLine("\n===== Result =====");

                for (int i = 0; i < NumberQuestions; i++)
                {
                    Console.WriteLine(Questions[i].Body);

                    Console.WriteLine($"Your Answer: {Questions[i].UserAnswerId}");

                    Console.WriteLine($"Right Answer: {Questions[i].RightAnswerId}");

                    if (Questions[i].UserAnswerId == Questions[i].RightAnswerId)
                        Console.WriteLine("Correct");
                    else
                        Console.WriteLine("Wrong");

                    Console.WriteLine($"Mark: {Questions[i].Mark}");
                    Console.WriteLine();
                }

                Console.WriteLine($"Final Grade = {total}");
                Console.WriteLine($"Exam Time = {Time}");
            }
            else
            {
                Console.WriteLine("Good Luck Next Time");
            }
        }
    }

}
