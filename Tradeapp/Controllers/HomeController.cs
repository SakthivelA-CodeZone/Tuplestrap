using Microsoft.AspNetCore.Mvc;
using Tradeapp.Model;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Tradeapp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            SqlConnection sqlConnection = new SqlConnection();
            sqlConnection.ConnectionString = " Integrated Security =SSPI;Persist Security Info=False;Initial Catalog=APPS;Data Source=HP640\\SQLEXPRESS;TrustServerCertificate=True ";
            sqlConnection.Open();
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.CommandText = "SELECT name FROM sys.tables WHERE name = 'ITEMS';";
            sqlCommand.Connection = sqlConnection;
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
            DataSet dataSet = new DataSet();
                sqlDataAdapter.Fill(dataSet);

            //List<Class1> products = new List<Class1>();

            //{ new Class1 { Name = "iPhone 17 Pro", Price = 120000 };
            //    new Class1 { Name = "iPad Pro", Price = 80000 };
            //   new Class1 { Name = "MacBook Air", Price = 150000 };

            //}


            Class1 meth = new Class1();
            {
                meth.Name = "Imac and ipad ";
                meth.Price = 120000;
            }



            //List<Class1> content = new List<Class1>();

            //content.Add(new Class1 { Name = "iPhone 17 Pro", Price = 120000 });


            //ViewBag.ContentList = content;

            TempData["Name"] = "IPhone gadgets";
            TempData["Description"] = "This is product made by apple";






            //List<Productseller> content1 = new List<Productseller>();
            //content1.Add(new Productseller
            //{
            //    product = new Class1 { Name = "iPhone 17 Pro", Price = 120000 },
            //    seller = new Seller { Sellerid = 1, SellerAddress = "chennai" }
            //});



            return View(meth);


        }
        public IActionResult About()

        {
            Class1 content = new Class1() { Name = "iPhone 17 Pro", Price = 120000 };

            Seller value = new Seller();
            value.Sellerid = 1;
            value.SellerAddress = "chennai";

            return View((value,content));  
        }
       
    }
}
