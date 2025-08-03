using RouteExamOOP_C_Basics.Exams;

namespace RouteExamOOP_C_Basics.Questions
{
    public class TrueFalse : Question
    {
        public TrueFalse()
        {
            Console.WriteLine(" True | False Question");
            Choices = new Answer[2];
            QuestionType = "TrueFalse Question";
            CorrectAnswer = new();
        }

        public override bool GetQuestionAnswer(int answer , int i)
        {
            if (answer > 0 && answer <= 2)
            {
                CorrectAnswer = new() {AnswerId = answer };
                if (i == 1)
                    CorrectAnswer.AnswerText = "True";
                else
                    CorrectAnswer.AnswerText = "False";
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
            Choices[0] = new() { answerId = 1 , answerText = "True" };
            Choices[1] = new() { answerId = 2, answerText = "False" };
            Console.WriteLine("1- True ");
            Console.WriteLine("2- False ");
            Console.WriteLine();
        }
        public override string ToString()
        {
            return "(1 for True | 2 for False)";
        }
    }
}
