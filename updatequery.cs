using Microsoft.Data.SqlClient;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {

            SqlConnection con = new SqlConnection(@"Data source=(localdb)\MSSQLLocalDB;Initial Catalog=ado;Integrated Security=true");

            Console.Write("Enter Your id no: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter New Book Title:");
            string title = Console.ReadLine();

            Console.Write("Enter New Author Name:");
            string author = Console.ReadLine();

            Console.Write("Enter New Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            SqlCommand cmd = new SqlCommand("update books set title=@title,author=@author,price=@price where id=@id", con);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@author", author);
            cmd.Parameters.AddWithValue("@price", price);


            con.Open();
            Console.Write("Press Y to Confirm updation ? : ");
            string i = Console.ReadLine();
            if (i == "Y" || i == "y")
            {
                int r = cmd.ExecuteNonQuery();
                Console.Write(r != 0 ? "Updated Successfully" : "No Record Found");
            }
            else
            {
                Console.WriteLine("Update Cancelled");
            }
            con.Close();
        }
    }
}
