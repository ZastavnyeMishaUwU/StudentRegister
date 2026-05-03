using StudentRegister.Models;

namespace StudentRegister.Services
{
    public interface IStudentService
    {
        List<Student> GetAll();

        Student? GetById(int id);

        List<Student> GetByAge(int age);

        void Add(Student student);
    }
}