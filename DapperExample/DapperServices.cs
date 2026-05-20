using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;



namespace DapperExample
{
    internal class DapperServices
    {
        string connectionString = "Server=.;Database=Test1;User Id=sa;Password=sasa@123;TrustServerCertificate=True;MultipleActiveResultSets=true";
        public void Read()
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                string query = "Select * from Students";
                var students = sqlConnection.Query<Students>(query).ToList();
                foreach (var student in students)
                {
                    Console.WriteLine($"No:{student.Student_Id} - Name:{student.StudentName} - Age:{student.Age} -Gender: {student.Gender} -Address: {student.Address}");
                }
            }

        }

        public void Insert()
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                string query = "Insert into Students(StudentName,Age,Gender,Address) values('Su Su',29,'Female','Yangon')";
                int result = sqlConnection.Execute(query);
                if (result > 0)
                {
                    Console.WriteLine("Insert Success");
                }


            }

        }

        public void Update()
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                string query = "Update Students set StudentName='Su Su Hlaing' where StudentName='Ba Ba'";
                int result = sqlConnection.Execute(query);
                if (result > 0)
                {
                    Console.WriteLine("Update Success");
                }

            }

        }

        public void Delete()
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                string query = "Delete from Students where StudentName='Su Su Hlaing'";
                int result = sqlConnection.Execute(query);
                if (result > 0)
                {
                    Console.WriteLine("Delete Success");
                }
            }
        }
    }
}
