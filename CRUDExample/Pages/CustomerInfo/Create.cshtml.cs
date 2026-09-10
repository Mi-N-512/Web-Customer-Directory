using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace CRUDExample.Pages.CustomerInfo
{
    public class CreateModel : PageModel
    {
        public Customerinfo CustomerInfo = new Customerinfo();
        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
        }
        public void OnPost() {
            CustomerInfo.name = Request.Form["name"];
            CustomerInfo.email = Request.Form["email"];
            CustomerInfo.phone = Request.Form["phone"];
            CustomerInfo.address = Request.Form["address"];

            if (CustomerInfo.name.Length == 0 || CustomerInfo.email.Length == 0
                || CustomerInfo.phone.Length == 0 || CustomerInfo.address.Length == 0)
            {
                errorMessage = "allfields are required";
                return;
            }
            try { 
            
            string connectionString = (System.Environment.GetEnvironmentVariable("CUSTOMER_DB_CONNECTION") ?? throw new System.InvalidOperationException("Set CUSTOMER_DB_CONNECTION"));
                using (SqlConnection connection = new SqlConnection(connectionString)) {
                    connection.Open();
                    string sql = "Insert into customer" +
                        "(name,email,phone,address) VALUES" +
                         "(@name,@email,@phone,@address);";
                    using (SqlCommand command = new SqlCommand(sql, connection)) {
                        command.Parameters.AddWithValue("@name", CustomerInfo.name);
                        command.Parameters.AddWithValue("@email", CustomerInfo.email);
                        command.Parameters.AddWithValue("@phone", CustomerInfo.phone);
                        command.Parameters.AddWithValue("@address", CustomerInfo.address);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }
            CustomerInfo.name = "";
            CustomerInfo.email = "";
            CustomerInfo.phone = "";
            CustomerInfo.address = "";
            successMessage = "Added succesfully!";

            Response.Redirect("/Customerinfo/Index");
        }
    }
}
