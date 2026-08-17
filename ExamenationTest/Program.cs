namespace ExamenationTest
{
    internal class Program
    {
      
            static void Main(string[] args)
            {
                int type;

                do
                {
                    Console.WriteLine("Enter Exam Type 1 Practical|2 Final Exam");

                } while (!int.TryParse(Console.ReadLine(), out type) || (type != 1 && type != 2));



                int time;

                do
                {
                    Console.WriteLine("Enter Exam Time (30 - 180)");

                } while (!int.TryParse(Console.ReadLine(), out time) || time < 30 || time > 180);


                int number;

                do
                {
                    Console.WriteLine("Enter Number Of Questions");

                } while (!int.TryParse(Console.ReadLine(), out number));
                Console.Clear();


                if (type == 1)
                {
                    PracticalExam exam = new PracticalExam(number);

                    exam.Time = time;
                    exam.CreateExam(number, 1);
                    Console.Clear();

                    exam.ShowExam();
              
                   

                }
                else
                {
                    FinalExam exam = new FinalExam(number);

                    exam.Time = time;
                    exam.CreateExam(number, 2);
                    Console.Clear();

                    exam.ShowExam();
                  

                }
            }
        }

    }

