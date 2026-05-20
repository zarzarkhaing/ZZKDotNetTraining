using System.Security.Cryptography.X509Certificates;

namespace ADO.NetCRUD
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ADOCRUD adoCRUD = new ADOCRUD();

            Console.WriteLine("Student Details:");
            adoCRUD.ReadData();
            Console.WriteLine("------------------------------");

            Console.WriteLine("Inserting new student...");
            adoCRUD.InsertData();
            Console.WriteLine("After Insert Student Details:");
            adoCRUD.ReadData();
            Console.WriteLine("------------------------------");

            Console.WriteLine("Updated Student Details:");
            adoCRUD.UpdateData();
            Console.WriteLine("After Update Student Details:");
            adoCRUD.ReadData();
            Console.WriteLine("------------------------------");

            Console.WriteLine("Deleted Student Details:");
            adoCRUD.DeleteData();
            Console.WriteLine("------------------------------");

            Console.WriteLine("Finsl Result Student Details:");
            adoCRUD.ReadData();
            Console.WriteLine("------------------------------");





        }
    }
}

