using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.UI;
using System.Xml.Linq;
using Board.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Board.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly string connStr = Environment.GetEnvironmentVariable("BOARD_DB_CONNECTION") ?? throw new InvalidOperationException("DB 연결 정보가 없습니다.");

        public ActionResult Index(PostListViewModel model)
        {
            return View(LoadPosts(model));
        }

        // 게시글 목록 로드
        private PostListViewModel LoadPosts(PostListViewModel model)
        {
            if (model.CurPage < 1)
                model.CurPage = 1;

            if (model.CntPerPage <= 0)
                model.CntPerPage = 20;

            // 게시글 목록 조회
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("dbo.usp_LoadPosts", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Content", System.Data.SqlDbType.NVarChar, -1).Value = string.IsNullOrWhiteSpace(model.Content) ? (object)DBNull.Value : model.Content;
                cmd.Parameters.Add("@Writer", System.Data.SqlDbType.NVarChar, 30).Value = string.IsNullOrWhiteSpace(model.Writer) ? (object)DBNull.Value : model.Writer;
                cmd.Parameters.Add("@CntPerPage", System.Data.SqlDbType.Int).Value = model.CntPerPage;
                cmd.Parameters.Add("@CurPage", System.Data.SqlDbType.Int).Value = model.CurPage;

                SqlParameter postCntParam = cmd.Parameters.Add("@PostCnt", SqlDbType.Int);
                postCntParam.Direction = ParameterDirection.Output;

                conn.Open();
                model.Posts = new List<PostModel>();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // 게시글 목록 조회 결과
                    while (reader.Read())
                    {
                        model.Posts.Add(new PostModel
                        {
                            Id = (int)reader["PostId"],
                            Writer = (string)reader["PostWriter"],
                            Content = (string)reader["PostContent"],
                            Date = (DateTime)reader["PostDate"],
                            Comments = new List<CommentModel>()
                        });
                    }

                    var postMAP = model.Posts.ToDictionary(p => p.Id);

                    // 댓글 목록 조회 결과
                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            int postId = (int)reader["PostId"];

                            postMAP[postId].Comments.Add(new CommentModel
                            {
                                CommentWriter = (string)reader["CommentWriter"],
                                CommentContent = (string)reader["CommentContent"],
                                CommentDate = (DateTime)reader["CommentDate"],
                                PostId = postId
                            });
                        }
                    }
                }

                int postCnt = (int)postCntParam.Value;
                model.PageCnt = postCnt / model.CntPerPage + (postCnt % model.CntPerPage > 0 ? 1 : 0);

                return model;
            }
        }

        [HttpPost]
        public ActionResult Write(PostSubmitModel model)
        {

            // 쿠키로부터 현재 사용자 UserIdx 로드
            var identity = (FormsIdentity)User.Identity;
            string userIdx = identity.Name;

            // 게시글 삽입
            string query = "INSERT INTO Posts(PostContent, UserIdx) VALUES (@PostContent, @UserIdx)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                cmd.Parameters.Add("@PostContent", System.Data.SqlDbType.NVarChar, -1).Value = model.PostContent;
                cmd.Parameters.Add("@UserIdx", System.Data.SqlDbType.Int).Value = int.Parse(userIdx);
                cmd.ExecuteNonQuery();

                return PartialView("_PostList", LoadPosts(new PostListViewModel()));
            }
        }

        // 댓글 목록 로드
        private List<CommentModel> LoadComments(int postId)
        {
            List<CommentModel> comments = new List<CommentModel>();

            const string query = @"
                SELECT
                    U.UserName AS CommentWriter,
                    C.CommentContent,
                    C.CommentDate
                FROM Comments AS C
                INNER JOIN Users AS U
                    ON C.UserIdx = U.UserIdx
                WHERE C.PostId = @PostId
                ORDER BY C.CommentDate ASC;";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();

                cmd.Parameters.Add("@PostId", System.Data.SqlDbType.Int).Value = postId;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        comments.Add(new CommentModel
                        {
                            CommentContent = (string)reader["CommentContent"],
                            CommentWriter = (string)reader["CommentWriter"],
                            CommentDate = (DateTime)reader["CommentDate"],
                            PostId = postId
                        });
                    }
                }

                return comments;
            }
        }

        // 댓글 작성
        [HttpPost]
        public ActionResult Comment(CommentSubmitModel model)
        {
            // 쿠키로부터 현재 사용자 UserIdx 로드
            var identity = (FormsIdentity)User.Identity;
            string userIdx = identity.Name;

            string query = "INSERT INTO Comments(CommentContent, PostId, UserIdx) VALUES (@CommentContent, @PostId, @UserIdx)";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                cmd.Parameters.Add("@CommentContent", System.Data.SqlDbType.NVarChar, -1).Value = model.CommentContent;
                cmd.Parameters.Add("@PostId", System.Data.SqlDbType.Int).Value = model.PostId;
                cmd.Parameters.Add("@UserIdx", System.Data.SqlDbType.Int).Value = int.Parse(userIdx);
                cmd.ExecuteNonQuery();
                return PartialView("_CommentList", LoadComments(model.PostId));
            }
        }
    }
}