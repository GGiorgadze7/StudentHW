using StudentHW.Models;

namespace StudentHW.Interfaces
{
    public class InMemoryStudentRepository : IStudentRepository
    {
        private readonly List<Student> _students = new();
        private int _nextId = 1;

        public Student Add(Student student)
        {
            student.Id = _nextId++;
            _students.Add(student);
           
            return student;
        }

        public bool DeleteById(int id)
        {
            var student = GetById(id);

            if (student == null)
            {
                return false;
            }

            _students.Remove(student);
            return true;


        }

        public List<Student> GetAll()
        {
            return _students.ToList();
        }

        public Student? GetById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }
    }
}
