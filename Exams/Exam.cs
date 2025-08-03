using RouteExamOOP_C_Basics.Questions;
using RouteExamOOP_C_Basics.Validations;
using System.Diagnostics;
namespace RouteExamOOP_C_Basics.Exams
{
    public abstract class Exam
    {
        private int grade = 0;
        private int totalMarks = 0;
        private string examType;
        private int questionsCount;
        private Subject subject;
        private Stopwatch examTime;
        private Question[] questions;

        public int Grade { get => grade; set => grade = value; }
        public int TotalMarks { get => totalMarks; set => totalMarks = value; }
        public string ExamType { get => examType; set => examType = value; }
        public int QuestionsCount { get => questionsCount; set => questionsCount = value; }
        public Subject Subject { get => subject; set => subject = value; }
        public Stopwatch ExamTime { get => examTime; set => examTime = value; }
        public Question[] Questions { get => questions; set => questions = value; }

        public void StartExam()
        {
            ExamTime = Stopwatch.StartNew();
            foreach (var item in Questions)
            {
                int j= 0;
                Console.WriteLine($"{item.QuestionType}        Mark {item.Mark}");
                Console.WriteLine();
                Console.WriteLine(item.QuestionBody);
                Console.WriteLine();
                for (int i = 0; i < item.Choices.Length; i++)
                {
                    Console.WriteLine($"{i + 1} - {item.Choices[i].answerText}");

                }
                Console.WriteLine($"Please Enter Answer Id{item.ToString()}");
                

              
                bool temp = Validation.IsValidAnswerId(Console.ReadLine() , out int result);
                item.GivenAnswer = new() {answerId = result , answerText = item.Choices[result-1].answerText };
                     
                
                bool flag= item.CheckAnswer( item.GivenAnswer.answerId, item.CorrectAnswer.answerId);
                if (flag)
                {
                    Grade += item.Mark;
                }
                
                j++;
            }
            ExamTime.Stop();
        }
        public abstract void ShowDataAfterExam();
       
        public abstract string QuestionTypeMessage();
       
    }
}
