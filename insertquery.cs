using Microsoft.Data.SqlClient;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            SqlConnection con = new SqlConnection(@"Data source=(localdb)\MSSQLLocalDB;Initial Catalog=ado;Integrated Security=true");
            
            Console.Write("Enter Book Title : ");
            string title = Console.ReadLine();
            Console.Write("Enter Author Name : ");
            string author = Console.ReadLine();
            Console.Write("Enter Book Price : ");
            float price =float.Parse( Console.ReadLine());

            
            SqlCommand cmd = new SqlCommand("insert into books(title,author,price) values(@t,@a,@p)", con);
            
            cmd.Parameters.AddWithValue("@t", title);
            cmd.Parameters.AddWithValue("@a", author);
            cmd.Parameters.AddWithValue("@p", price);
            
            con.Open();
            
            int r = cmd.ExecuteNonQuery();
            Console.Write(r != 0 ? "Inserted" : "Failed");
            
            con.Close();
        }
    }
}
