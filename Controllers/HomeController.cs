using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.Mvc;


using Microsoft.Data.SqlClient;


namespace Board.Controllers
{
    public class HomeController : Controller
    {
        string connStr;
        SqlConnection conn;
        List<(string content, string writer, int id, DateTime date)> posts;

        public class PostModel
        {
            public string Writer { get; set; }
            string content { get; set; }
            string writer { get; set; }
            int id { get; set; }
            DateTime date { get; set; }

        }

        public HomeController()
        {
            connStr = "Data Source=localhost;Initial Catalog=BoardDB;Integrated Security=True;Trust Server Certificate=True;";
            conn = new SqlConnection(connStr);
            posts = new List<(string content, string writer, int id, DateTime date)>();
        }

        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*", Location = OutputCacheLocation.None)]
        public async Task<ActionResult> Index()
        {
            // DB 연결
            conn.Open();

            // post 조회
            const string loadQuery = "SELECT * FROM Posts ORDER BY PostId DESC";

            SqlCommand command = new SqlCommand(loadQuery, conn);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                posts.Add((reader.GetString(0), reader.GetString(1), reader.GetInt32(2), reader.GetDateTime(3)));
            }
            reader.Close();
            conn.Close();

            return View(posts);
        }

        public class CommonModel
        {
            public string Writer { get; set; }
            public string Content { get; set; }

        }

        [HttpGet]
        public ActionResult Search(CommonModel model)
        {
            // DB 연결
            conn.Open();

            // post 조회
            const string query = "" +
                "SELECT * " +
                "FROM Posts " +
                "WHERE (@Writer IS NULL OR PostWriter=@Writer )" +
                "AND (@Content IS NULL OR PostContent LIKE CONCAT('%', @Content, '%') )" +
                "ORDER BY PostId DESC";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@Content", System.Data.SqlDbType.Text).Value = model.Content;
            cmd.Parameters.Add("@Writer", System.Data.SqlDbType.VarChar, 30).Value = model.Writer;

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                posts.Add((reader.GetString(0), reader.GetString(1), reader.GetInt32(2), reader.GetDateTime(3)));
            }
            reader.Close();
            conn.Close();

            return posts;
        }

        [HttpPost]
        public bool Write(CommonModel model)
        {
            conn.Open();
            DateTime now = DateTime.Now;

            string query = "INSERT INTO Posts(PostContent, PostWriter, PostDate) VALUES (@Content, @Writer, @Date)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@Content", System.Data.SqlDbType.Text).Value = model.Content;
            cmd.Parameters.Add("@Writer", System.Data.SqlDbType.VarChar, 30).Value = model.Writer;
            cmd.Parameters.Add("@Date", System.Data.SqlDbType.DateTime2).Value = now;
            cmd.ExecuteNonQuery();
            conn.Close();

            return true;
        }
    }
}