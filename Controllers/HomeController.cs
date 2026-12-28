using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using Board.Models;
using Microsoft.Data.SqlClient;

namespace Board.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly string connStr = Environment.GetEnvironmentVariable("BOARD_DB_CONNECTION") ?? throw new InvalidOperationException("DB 연결 정보가 없습니다.");

        // Post 목록 로드
        private PostListViewModel LoadPosts(PostListViewModel model)
        {
            const string query = @"
                SELECT PostId, PostWriter, PostContent, PostDate, COUNT(PostId) OVER() AS PostCnt 
                FROM Posts 
                WHERE (@Writer IS NULL OR PostWriter LIKE CONCAT('%', @Writer, '%') ) 
                AND (@Content IS NULL OR PostContent LIKE CONCAT('%', @Content, '%') ) 
                ORDER BY PostId DESC 
                OFFSET (@CntPerPage * (@CurPage - 1)) ROWS 
                FETCH NEXT @CntPerPage ROWS ONLY";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();

                cmd.Parameters.Add("@Content", System.Data.SqlDbType.NVarChar, -1).Value = string.IsNullOrWhiteSpace(model.Content) ? (object)DBNull.Value : model.Content;
                cmd.Parameters.Add("@Writer", System.Data.SqlDbType.NVarChar, 30).Value = string.IsNullOrWhiteSpace(model.Writer) ? (object)DBNull.Value : model.Writer;
                cmd.Parameters.Add("@CntPerPage", System.Data.SqlDbType.Int).Value = model.CntPerPage;
                cmd.Parameters.Add("@CurPage", System.Data.SqlDbType.Int).Value = model.CurPage;

                model.Posts = new List<PostModel>();
                int postCnt = 0;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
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
                }
                model.PageCnt = postCnt / model.CntPerPage + (postCnt % model.CntPerPage > 0 ? 1 : 0);

                return model;
            }
        }

        public ActionResult Index(PostListViewModel model)
        {
            return View(LoadPosts(model));
        }

        [HttpPost]
        public ActionResult Write(WriteModel model)
        {
            string query = "INSERT INTO Posts(PostContent, PostWriter) VALUES (@Content, @Writer)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                cmd.Parameters.Add("@Content", System.Data.SqlDbType.NVarChar, -1).Value = model.Content;
                cmd.Parameters.Add("@Writer", System.Data.SqlDbType.NVarChar, 30).Value = model.Writer;
                cmd.ExecuteNonQuery();

                return PartialView("_PostList", LoadPosts(new PostListViewModel()));
            }
        }
    }
}