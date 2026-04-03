using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Data.Interfaces;
using DAL.Models;
using Microsoft.Identity.Client;

namespace Console_Student_Class_01
{
    public class StudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService (IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task DisplayStudentListAsync()
        {
            var students = await _studentRepository.GetAllAsync();
            var sortedStudents = students.OrderBy(s => s.StudentName).ToList();
            _studentRepository
            foreach(Student s in students)
            {
                Console.WriteLine("Student List Item");
                Console.WriteLine("Student ID : " + s.StudentID);
                Console.WriteLine("Student Name : " + s.StudentName);
                Console.WriteLine("Student Surename : " + s.StudentSurename);
                Console.WriteLine("Student Email : " + s.StudentEmail);
                Console.WriteLine("------------------------------------------------");

            }   
            PublicClientApplication async async Task AddStudentAsync(Student student)
            {
                int newStudentID = await _studentRepository.CreateAsync(student);
                Console.WriteLine($"New student added with ID: {newStudentId}");
                Console.WriteLine("-------------------------------------------------");
            }



        }

    }
}
