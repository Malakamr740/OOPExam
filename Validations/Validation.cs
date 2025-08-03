namespace RouteExamOOP_C_Basics.Validations
{
    public static class Validation
    {
        //Validates Input of Exam / Question Type Choice
        public static bool IsValidTypeChoice(string input, out int result)
        {
            if (int.TryParse(input, out result) && (result == 1 || result == 2))
            {
                return true;
            }
            else
            {
                Console.WriteLine("Please Enter a Valid Choice !");
                return false;
            }
        }

        //Validates Input of Exam Time
        public static bool IsValidExamTime(string input, out int result)
        {
            if (int.TryParse(input, out result) && result >= 10 && result <= 180)
            {
                return true;   
            }
            else
            {
                Console.WriteLine("Please Enter a Valid Time in Minutes !");
                return false;
            }
        }

        //Validates Input of Questions Number
        public static bool IsValidQuestionsNumber(string input, out int result)
        {
            if (int.TryParse(input, out result) && result > 0)
            {
                return true;
            }
            else
            {
                Console.WriteLine("Please Enter a Number of Questions !");
                return false;
            }
        }
        public static bool IsValidMark(string input, out int result)
        {
            if (int.TryParse(input, out result) && result >= 1)
            {
                return true;
            }
            else
            {
                Console.WriteLine("Please Enter a Valid Mark!");
                return false;
            }
        }
        public static bool IsValidAnswerId(string input, out int result)
        {
            if (int.TryParse(input, out result) && (result == 1 || result == 2 || result == 3))
            {
                return true;
            }
            else
            {
                Console.WriteLine("Please Enter a Valid Choice !");
                return false;
            }

        }

    }
}
