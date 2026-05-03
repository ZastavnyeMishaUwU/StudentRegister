using StudentRegister.Models;

namespace StudentRegister.Services
{
    public class StudentService : IStudentService
    {
        private static List<Student> students = new List<Student>();
        private static int nextId = 1;

        public List<Student> GetAll()
        {
            return students;
        }

        public Student? GetById(int id)
        {
            return students.FirstOrDefault(student => student.Id == id);
        }

        public List<Student> GetByAge(int age)
        {
            return students
                .Where(student => student.Age == age)
                .ToList();
        }

        public void Add(Student student)
        {
            student.Id = nextId++;
            student.CreatedAt = DateTime.Now;

            students.Add(student);
        }
    }
}