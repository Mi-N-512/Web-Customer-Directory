using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Xml.Linq;
namespace CRUDExample.Pages.CustomerInfo
{
    public class IndexModel : PageModel
    {
        public List<Customerinfo> listcustomers = new List<Customerinfo>();
        public void OnGet()
        {
            try {
                string connectionString = (System.Environment.GetEnvironmentVariable("CUSTOMER_DB_CONNECTION") ?? throw new System.InvalidOperationException("Set CUSTOMER_DB_CONNECTION"));
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    String sql = "Select * from customer";
                    using (SqlCommand command = new SqlCommand(sql, connection)) {
                        using (SqlDataReader reader = command.ExecuteReader()) {

                            while (reader.Read())
                                {
                                Customerinfo customerinfo = new Customerinfo();
                                customerinfo.id = "" + reader.GetInt32(0);
                                customerinfo.name =  reader.GetString(1);
                                customerinfo.email =  reader.GetString(2);
                                customerinfo.phone =  reader.GetString(3);
                                customerinfo.address =  reader.GetString(4);
                                customerinfo.created_at =  reader.GetDateTime(5).ToString();

                                listcustomers.Add(customerinfo);
                            }
                            

                        }

                    }

                }
            }catch (Exception ex) { 
            Console.WriteLine("Exception: "+ ex.ToString());
            }
    }
    }
    public class Customerinfo { 
    
    public string id;
    public string name;
    public string email;
    public string phone;
    public string address;
    public string created_at;
        

    }
}


