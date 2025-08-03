using RouteExamOOP_C_Basics.Questions;

namespace RouteExamOOP_C_Basics.Exams
{
    internal class PracticalExam : Exam
    {
        private int examDuration;
        private int questionsCount;
       
        public int ExamDuration { get { return examDuration; } set { ExamDuration = value; } }
        public int QuestionsCount { get { return questionsCount; } set { questionsCount = value; } }

        public PracticalExam(int Duration, int QuestionCount)
        {
            examDuration = Duration;
            questionsCount = QuestionCount;
            Questions = new Question[QuestionCount];
            ExamType = "Practical Exam";
        }



        public override void ShowDataAfterExam()
        {
            Console.Clear();
            for (int i = 0; i < Questions.Length; i ++) {
                Console.WriteLine($"Question {i+1} Answwer is {Questions[i].CorrectAnswer.answerText}");
            }
        }

        public override string QuestionTypeMessage()
        {
            return $"Question {Question.QuestionNumber+1}";
            
        }

       
    }
}
