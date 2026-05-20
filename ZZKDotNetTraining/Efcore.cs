using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZZKDotNetTraining.AppDbContextModels;

namespace ZZKDotNetTraining
{
    public class Efcore
    {
        // Read all data from the database
        public void Read()
        {
            //using var context = new AppDbContext();
            //Console.WriteLine("--- Reading data using EF Core ---");
            //TblStudent? student = context.TblStudents.FirstOrDefault();

            ////if (!students.Any())
            ////{
            ////    Console.WriteLine("No students found.");
            ////    return;
            ////}


            //if (student == null)
            //{
            //    Console.WriteLine("No student found.");
            //    return;
            //}


            //Console.WriteLine($"ID: {student.StudentId}, No: {student.StudentNo}, Name: {student.StudentName}");


            using var context = new AppDbContext();
            Console.WriteLine("--- Reading data using EF Core ---");

            List<Student> students = context.Students.ToList();

            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }

            foreach (Student student in students)
            {
                Console.WriteLine($"ID: {student.StudentId}, Name: {student.StudentName}, Age: {student.Age}, Gender:{student.Gender}, Address: {student.Address}");
            }
        }

        // Edit data by ID
        public void Edit(int studentId)
        {
            using var context = new AppDbContext();
            var student = context.Students
                .FirstOrDefault(s => s.StudentId == studentId);

            if (student is null)
            {
                Console.WriteLine($"Student with ID {studentId} not found.");
                return;
            }

            Console.WriteLine("--- Editing Student ---");
            Console.WriteLine($"ID: {student.StudentId}");
            Console.WriteLine($"Student Name: {student.StudentName}");
            Console.WriteLine($"Student Age: {student.Age}");
            Console.WriteLine("-----------------------");
        }

        // Create new data
        public void Create(string studentName,int age, string gender, string address)
        {
            using var context = new AppDbContext();
            var student = new Student
            {
                
                StudentName = studentName,
                Age= age,
                Gender = gender,
                Address = address,
                
            };

            context.Students.Add(student);
            int result = context.SaveChanges();

            string message = result > 0 ? "Saving Successful." : "Saving Failed.";
            Console.WriteLine(message);
        }

        // Update data by ID
        public void Update(int studentId, string studentName, string address)
        {
            using var context = new AppDbContext();
            var student = context.Students
                .Where(s => s.StudentName == "Ba Kyaw").FirstOrDefault();

            if (student is null)
            {
                Console.WriteLine($"Student with ID {studentId} not found for updating.");
                return;
            }

            student.StudentName = studentName;
            student.Address = address;
            int result = context.SaveChanges();

            string message = result > 0 ? "Updating Successful." : "Updating Failed.";
            Console.WriteLine(message);
        }

        // Delete data by ID (Soft Delete)
        public void Delete(int studentId)
        {
            using var context = new AppDbContext();
            var student = context.Students.Where(s => s.StudentName == "Ba Ba").FirstOrDefault();

            if (student is null)
            {
                Console.WriteLine($"Student with ID {studentId} not found for deleting.");
                return;
            }

            student.DeleteFlag = true; // Set the flag to 1 for soft delete
            context.Students.Remove(student);
            int result = context.SaveChanges();

            string message = result > 0 ? "Deleting Successful." : "Deleting Failed.";
            Console.WriteLine(message);
        }
    }
}

