using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADO.NetCRUD
{
    public class ADOCRUD
    {
        string connectionString = "Server=.;Database=Test1;User Id=sa;Password=sasa@123;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";

        public void ReadData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT * FROM Students";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    int id = Convert.ToInt32(dr["Student_Id"]);
                    string name = dr["StudentName"].ToString();
                    int age = Convert.ToInt32(dr["Age"]);
                    string gender = dr["Gender"].ToString();
                    string address = dr["Address"].ToString();
                    Console.WriteLine($"StudentId: {id},Name: {name}, Age: {age}, Gender: {gender},Address: {address}");
                }
            }
        }



        public void InsertData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "INSERT INTO Students(StudentName, Age, Gender, Address) VALUES('Mg Mg', 22, 'Male', '123 Main St')";
                SqlCommand command = new SqlCommand(query, con);
                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    Console.WriteLine("Data inserted successfully.");
                }
            }
        }

        public void UpdateData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "UPDATE Students SET StudentName='John' WHERE StudentName='Mg Mg'";
                SqlCommand cmd = new SqlCommand(query, con);
                int rowsAffected = cmd.ExecuteNonQuery();
                Console.WriteLine($"{rowsAffected} row(s) updated.");
            }
        }

        public void DeleteData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "DELETE FROM Students WHERE StudentName='John'";
                SqlCommand cmd = new SqlCommand(query, con);
                int rowsAffected = cmd.ExecuteNonQuery();
                Console.WriteLine($"{rowsAffected} row(s) deleted.");
            }
        }
    }
}

