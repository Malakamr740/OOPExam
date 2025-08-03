using RouteExamOOP_C_Basics.Exams;
namespace RouteExamOOP_C_Basics.Questions
{
    public class MCQ : Question
    {
        public MCQ()
        {
            Console.WriteLine("MCQ Question");
            Choices = new Answer[4];
            QuestionType = "MCQ Question";
            CorrectAnswer = new Answer();
        }

        public override bool GetQuestionAnswer(int answer , int i)
        {
            if (answer > 0 && answer <= 3)
            {
                CorrectAnswer.answerId = answer ;
                CorrectAnswer.AnswerText = Choices[CorrectAnswer.AnswerId].AnswerText;
                return true;
            }
            else
            {
                Console.WriteLine("Enter Valid Answer Id");
                return false;
            }
        }

        public override void GetQuestionChoices()
        {
            for(int i = 1; i <=3; i++)
            {
                Console.WriteLine($"Please Enter Choice Number {i} ");
                Choices[i] = new Answer();
                Choices[i].answerText = Console.ReadLine();
                CorrectAnswer.answerId = i ;
            }
        }

        public override string ToString()
        {
            return " 1 / 2 / 3";
        }
    }
    
}
