using RouteExamOOP_C_Basics.Exams;

namespace RouteExamOOP_C_Basics.Questions
{
    public abstract class Question
    {
        private int mark;
        private static int questionNumber = 0;
        private Answer correctAnswer;
        private Answer []choices;
        private string questionBody;
        private string questionType;
        private Answer givenAnswer;

        public int Mark { get => mark; set => mark = value; }
        public static int QuestionNumber { get => questionNumber; set => questionNumber = value; }
        public Answer CorrectAnswer { get => correctAnswer; set => correctAnswer = value; }
        public Answer []Choices { get => choices; set => choices = value; }
        public string QuestionBody { get => questionBody; set => questionBody = value; }
        public string QuestionType { get => questionType; set => questionType = value; }
        public Answer GivenAnswer { get => givenAnswer; set => givenAnswer = value; }

        public abstract void GetQuestionChoices();

        public void GetQuestionBody() {
            Console.WriteLine("Please Enter Question Body");
            do
            {
                QuestionBody = Console.ReadLine();
                
            }
            while (QuestionBody is null);
        }

        public void GetQuestionMark(int Marks) {
            if(Marks > 0)
              Mark = Marks;
        }

        public bool CheckAnswer(int answer , int correctAnswer ) { 
            if (answer == correctAnswer)
                return true;
            else
                return false;

        }
        public abstract bool GetQuestionAnswer(int answer , int i);
        

       
    }
}
