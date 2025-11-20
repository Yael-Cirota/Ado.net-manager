using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using System.Data.SqlClient;
using System.Data;
using System.Reflection.Metadata.Ecma335;
using Microsoft.Data.SqlClient;

namespace Ado.net
{
    class DataAccess
    {
        public int InsertCategories(string conectionString)
        {
            string categoryName;
            int rowsAffected = 0;


            string query1 = "INSERT INTO Categories_tbl(Category_name)" + "VALUES(@category_name)";

            string continueLoop = "y";
            while (continueLoop == "y")
            {
                Console.WriteLine("insert category name");
                categoryName = Console.ReadLine();

                using (SqlConnection cn = new SqlConnection(conectionString))
                using (SqlCommand cmd = new SqlCommand(query1, cn))
                {
                    cmd.Parameters.Add("@Category_name", SqlDbType.VarChar, 100).Value = categoryName;
                    cn.Open();
                    rowsAffected += cmd.ExecuteNonQuery();
                    cn.Close();
                }

                Console.WriteLine("would you like to continue - y/n");
                continueLoop = Console.ReadLine();

            }
            return rowsAffected;
        }

        public int InsertProducts(string conectionString) {

            string Product_name, Product_description = "", Product_img_url;
            int rowsAffected = 0, Category_id, Product_price;

            string continueLoop = "y";
            while (continueLoop == "y")
            {
                Console.WriteLine("insert product name");
                Product_name = Console.ReadLine();
                Console.WriteLine("insert category id");
                Category_id = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("insert product discription");
                Product_description = Console.ReadLine();
                Console.WriteLine("insert product price");
                Product_price = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("insert product picture url");
                Product_img_url = Console.ReadLine();

                string query2 = "INSERT INTO Products_tbl(Product_name, Category_id, Product_description, Product_price, Product_img_url)"
                                + "VALUES(@Product_name, @Category_id, @Product_description, @Product_price, @Product_img_url)";

                using (SqlConnection cn = new SqlConnection(conectionString))
                using (SqlCommand cmd = new SqlCommand(query2, cn))
                {
                    cmd.Parameters.Add("@Product_name", SqlDbType.VarChar, 100).Value = Product_name;
                    cmd.Parameters.Add("@Category_id", SqlDbType.Int, 100).Value = Category_id;
                    cmd.Parameters.Add("@Product_description", SqlDbType.VarChar, 100).Value = Product_description;
                    cmd.Parameters.Add("@Product_price", SqlDbType.Int, 100).Value = Product_price;
                    cmd.Parameters.Add("@Product_img_url", SqlDbType.VarChar, 100).Value = Product_img_url;
                    cn.Open();
                    rowsAffected += cmd.ExecuteNonQuery();
                    cn.Close();
                }

                Console.WriteLine("would you like to continue - y/n");
                continueLoop = Console.ReadLine();
            }

            return rowsAffected;
        }

        public void ReadData(string conectionString, string table){
            string queryString = $"select * from {table}";
            using (SqlConnection cn = new SqlConnection(conectionString))
            {
                SqlCommand cmd = new SqlCommand(queryString, cn);

                try
                {
                    cn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader[0]}, {reader[1]}, {reader[2]}, {reader[3]}, {reader[4]}, {reader[5]}");
                    }
                    cn.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.ReadLine();
            }
        }
    }
}