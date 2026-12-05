using Microsoft.AspNetCore.Mvc;
using StudentHW.Models;

namespace StudentHW.Interfaces
{
    public interface IStudentRepository
    {
         Student Add(Student student);
         List<Student> GetAll();
         Student? GetById(int id);
         bool DeleteById(int id);
    }
}
