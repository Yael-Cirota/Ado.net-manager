namespace Ado.net
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            DataAccess da = new DataAccess();
            string connectionString = "Data Source=srv2\\pupils;Initial Catalog=shop_216241885;" +
                "Integrated Security=True;Trust Server Certificate=True";
            //da.InsertCategories(connectionString);
            da.InsertProducts(connectionString);
        }
    }
}
