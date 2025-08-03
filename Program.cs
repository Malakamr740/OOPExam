using RouteExamOOP_C_Basics.Exams;
using RouteExamOOP_C_Basics.Questions;
using RouteExamOOP_C_Basics.Validations;
using System.Diagnostics;
namespace RouteExamOOP_C_Basics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int questionsNumber, examTime, examType;
            bool answer;
            do
            {
                Console.WriteLine("Please Enter the type of Exam (1 for Practical | 2 for Final)");
                answer = Validation.IsValidTypeChoice(Console.ReadLine(), out examType);
            }
            while (!answer);

            do
            {
                Console.WriteLine("Please Enter the time for Exam from (10 min to 180 min)");
                answer = Validation.IsValidExamTime(Console.ReadLine(), out examTime);

            }
            while (!answer);

            do
            {
                Console.WriteLine("Please Enter the Number of Questions");
                answer = Validation.IsValidQuestionsNumber(Console.ReadLine(), out questionsNumber);
            }
            while (!answer);
          

          
            Exam exam1 = new PracticalExam(examTime , questionsNumber);
            if (examType == 1)
            {
                exam1 = new PracticalExam(examTime, questionsNumber);
            }
            else if (examType == 2)
            {
                exam1 = new FinalExam(examTime, questionsNumber);
            }
            else
            {
                Console.WriteLine("Invalid Exam Type Selected.");
            }
            
        
            for (int i = 0; i < questionsNumber; i++) {

                //Input Questions
                int questionType;
                if (examType == 1)
                {
                    Console.WriteLine(exam1.QuestionTypeMessage());
                    exam1.Questions[i] = new MCQ();
                    exam1.Questions[i].GetQuestionBody();
                    Console.WriteLine(exam1.Questions[i].QuestionBody);
                }
                else
                {
                    do {
                        Console.WriteLine(exam1.QuestionTypeMessage());
                        answer = Validation.IsValidTypeChoice(Console.ReadLine(), out questionType);
                        if (questionType == 1)
                            {
                            exam1.Questions[i] = new MCQ();
                            exam1.Questions[i].GetQuestionBody();
                        }
                        else if (questionType == 2)
                        {
                            exam1.Questions[i] = new TrueFalse();
                            exam1.Questions[i].GetQuestionBody();
                        }
                        else
                        {
                            i--; 
                            continue;
                        }
                    }
                    while (!answer);
                }


                //Input Marks
                Console.WriteLine("Please Enter Question Mark");
                answer = false;
                int marks = 0;
                while(!answer)
                    answer = Validation.IsValidMark(Console.ReadLine(), out  marks);
                exam1.Questions[i].GetQuestionMark(marks);
                exam1.TotalMarks += marks;

                //Get Answers Choices
                exam1.Questions[i].GetQuestionChoices();
              

                //GetAnswerId
                do
                {
                    Console.WriteLine("Please Enter the Answer Id ");
                    answer = exam1.Questions[i].GetQuestionAnswer(int.Parse(Console.ReadLine()), i);
                }
                while (!answer);
            }

            Console.Clear();
            string startExam;
            do
            {
                Console.WriteLine("Do you want to Start the Exam (Y | N)");
                startExam = Console.ReadLine();
            }
            while (startExam.ToLower() != "y" && startExam.ToLower() != "n" && startExam is not null);
            
            Console.Clear();

            

            exam1.StartExam();
            exam1.ShowDataAfterExam();



            
        }
    }
}
