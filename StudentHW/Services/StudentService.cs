using StudentHW.Interfaces;
using StudentHW.Models;

namespace StudentHW.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository rep)
        {
            _repository = rep;
        }

        public Student Add(Student student)
        {
            if(string.IsNullOrWhiteSpace(student.Name))
            {
                throw new ArgumentException("Name is Empty");
            }

            if (string.IsNullOrWhiteSpace(student.Surname))
            {
                throw new ArgumentException("Surname is Empty");
            }

            return _repository.Add(student);
        }

        public bool DeleteById(int id)
        {
            return _repository.DeleteById(id);
        }

        public List<Student> GetAll()
        {
            return _repository.GetAll();
        }

        public Student? GetById(int id)
        {
            return _repository.GetById(id);
        }
    }
}
