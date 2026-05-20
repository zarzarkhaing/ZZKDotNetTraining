namespace DapperExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DapperServices ds = new DapperServices();
            Console.WriteLine("Student List Detail");
            ds.Read();
            Console.WriteLine("-----------------");

            Console.WriteLine("Insert Student Detail");
            ds.Insert();
            Console.WriteLine("-----------------");

            Console.WriteLine("After inserting Student List Detail");
            ds.Read();
            Console.WriteLine("-----------------");

            Console.WriteLine("Update Student Detail");
            ds.Update();
            Console.WriteLine("-----------------");

            Console.WriteLine("After Updating Student List Detail");
            ds.Read();
            Console.WriteLine("-----------------");

            Console.WriteLine("Delete Student Detail");
            ds.Delete();
            Console.WriteLine("-----------------");

            Console.WriteLine("Final Student List Detail");
            ds.Read();
            Console.WriteLine("-----------------");

        }
    }
}
