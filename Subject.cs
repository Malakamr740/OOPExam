using RouteExamOOP_C_Basics.Exams;
namespace RouteExamOOP_C_Basics
{
    public class Subject
    {

        private int id;
        private string name;
        private Exam exam;

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public Exam Exam { get => exam; set => exam = value; }

        public Subject(int id, string Name, Exam exam, string name)
        {
            id++;
            this.Id = id;
            this.Name = Name;
            this.Exam = exam;
            this.Name = name;
        }
    }
}
