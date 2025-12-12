using Microsoft.Data.SqlClient;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SqlConnection con = new SqlConnection(@"Data source=(localdb)\MSSQLLocalDB;Initial Catalog=ado;Integrated Security=true");

            Console.Write("Enter Book ID to Fetch: ");
            int id = int.Parse(Console.ReadLine());

            SqlCommand cmd = new SqlCommand("select * from books where id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            SqlDataReader sdr = cmd.ExecuteReader();

            if (sdr.Read())
            {
                Console.WriteLine("\n---- Book Details ----");
                Console.WriteLine("ID     : " + sdr["id"]);
                Console.WriteLine("Title   : " + sdr["title"]);
                Console.WriteLine("Author : " + sdr["author"]);
                Console.WriteLine("Price  : " + sdr["price"]);
            }
            else
            {
                Console.WriteLine("No Record Found");
            }

            con.Close();
        }
    }
}
