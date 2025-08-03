using RouteExamOOP_C_Basics.Questions;
using System.Diagnostics;

namespace RouteExamOOP_C_Basics.Exams
{
    internal class FinalExam : Exam
    {
       
        private int examDuration;
        private int questionsCount;
        public int ExamDuration { get { return ExamDuration; } set { ExamDuration = value; } }
        public int QuestionsCount { get { return questionsCount; } set { questionsCount = value; } }
      
        public FinalExam(int Duration , int QuestionCount)
        {
            examDuration = Duration;
            questionsCount = QuestionCount;
            Questions = new Question[QuestionCount];
            ExamType = "Final Exam";
        }
 
        public override void ShowDataAfterExam()
        {
            Console.Clear();
            foreach (var item in Questions) {
                int num = 1;
                Console.WriteLine($"Question {num} : {item.QuestionBody}");
                Console.WriteLine($"Your Answer : {item.GivenAnswer.answerText}");
                Console.WriteLine($"Correct Answer : {item.CorrectAnswer.AnswerText}");
                Console.WriteLine();
                num++;
            }
            Console.WriteLine($"You Grade is {Grade} from {TotalMarks}");
            Console.WriteLine($"Time = {ExamTime}");
            Console.WriteLine("Thank You !");
        }

        public override string QuestionTypeMessage()
        {
            return "Please Enter the Type of Question (1 for MCQ | 2 for True / False)";
        }

    }
}

