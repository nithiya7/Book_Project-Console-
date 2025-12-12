using Microsoft.Data.SqlClient;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            SqlConnection con = new SqlConnection(@"Data source=(localdb)\MSSQLLocalDB;Initial Catalog=ado;Integrated Security=true");
         
            Console.Write("Enter Your id no: ");
            int  id =int.Parse(Console.ReadLine());

            SqlCommand cmd = new SqlCommand("delete from books where id=@id", con);
         
            cmd.Parameters.AddWithValue("@id", id);
     
            con.Open();
            Console.Write("Press Y to Confirm deletion ? : ");
            string i = Console.ReadLine();
            if (i == "Y" || i == "y") 
            {
                int r = cmd.ExecuteNonQuery();
                Console.Write(r != 0 ? "Inserted" : "Failed");
            }
            else
            {
                Console.WriteLine("Cancelled");
            }
            con.Close();
        }
    }
}
