using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using Board.Models;

namespace Board.Controllers
{
    public class HomeController : Controller
    {

        string connStr;
        SqlConnection conn;

        // 생성자 변수 초기화
        public HomeController()
        {
            connStr = "Data Source=localhost;Initial Catalog=Board;Integrated Security=True;Trust Server Certificate=True;";
            conn = new SqlConnection(connStr);
        }

        // Post 목록 로드
        private PostListViewModel LoadPosts(PostListViewModel model)
        {
            conn.Open();
            const string query = @"
                SELECT *, COUNT(*) OVER() AS PostCnt 
                FROM Posts 
                WHERE (@Writer IS NULL OR PostWriter=@Writer)
                AND (@Content IS NULL OR PostContent LIKE CONCAT('%', @Content, '%') ) 
                ORDER BY PostId DESC 
                OFFSET (@CntPerPage * (@CurPage - 1)) ROWS 
                FETCH NEXT @CntPerPage ROWS ONLY";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.Add("@Content", System.Data.SqlDbType.NVarChar, -1).Value = string.IsNullOrWhiteSpace(model.Content) ? (object)DBNull.Value : model.Content;
            cmd.Parameters.Add("@Writer", System.Data.SqlDbType.NVarChar, 30).Value = string.IsNullOrWhiteSpace(model.Writer) ? (object)DBNull.Value : model.Writer;
            cmd.Parameters.Add("@CntPerPage", System.Data.SqlDbType.Int).Value = model.CntPerPage;
            cmd.Parameters.Add("@CurPage", System.Data.SqlDbType.Int).Value = model.CurPage;

            SqlDataReader reader = cmd.ExecuteReader();

            model.Posts = new List<PostModel>();
            int postCnt = 0;

            while (reader.Read())
            {
                postCnt = (int)reader["PostCnt"];
                model.Posts.Add(new PostModel
                {
                    Id = reader.GetInt32(0),
                    Writer = reader.GetString(1),
                    Content = reader.GetString(2),
                    Date = reader.GetDateTime(3)
                });
            }
            model.PageCnt = postCnt / model.CntPerPage + (model.Posts.Count % model.CntPerPage > 0 ? 1 : 0);

            reader.Close();
            conn.Close();

            return model;
        }

        // Index 메인 뷰
        public ActionResult Index(PostListViewModel model)
        {
            return View(LoadPosts(model));
        }

        [HttpPost]
        public ActionResult Write(WriteModel model)
        {
            conn.Open();
            string query = "INSERT INTO Posts(PostContent, PostWriter) VALUES (@Content, @Writer)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@Content", System.Data.SqlDbType.NVarChar, -1).Value = model.Content;
            cmd.Parameters.Add("@Writer", System.Data.SqlDbType.NVarChar, 30).Value = model.Writer;
            cmd.ExecuteNonQuery();
            conn.Close();

            return PartialView("_PostList", LoadPosts(new PostListViewModel()));
        }
    }
}