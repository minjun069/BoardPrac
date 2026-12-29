using System;
using System.Drawing.Drawing2D;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.UI.WebControls;
using Board.Models;
using Isopoh.Cryptography.Argon2;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;

namespace Board.Controllers
{
    public class AccountController : Controller
    {
        private readonly string connStr = Environment.GetEnvironmentVariable("BOARD_DB_CONNECTION") ?? throw new InvalidOperationException("DB 연결 정보가 없습니다.");

        public AccountController() { }

        public ActionResult Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpGet]
        public ActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model)
        {
            // 사용자 입력값 검증
            if (!ModelState.IsValid)
                return View("Index", model);

            bool loginResult = false;

            string passwordHash = null;
            CookieModel cookieModel = null;
            int userIdx = -1;

            string query = "SELECT UserIdx, UserPassword, UserName FROM Users WHERE UserId = @Id";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                cmd.Parameters.Add("@Id", System.Data.SqlDbType.NVarChar, 30).Value = model.Id;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        passwordHash = reader["UserPassword"].ToString();
                        userIdx = Convert.ToInt32(reader["UserIdx"]);
                        cookieModel = new CookieModel
                        {
                            UserId = model.Id,
                            UserName = reader["UserName"].ToString()
                        };
                    }
                }
            }

            loginResult = passwordHash != null && Argon2.Verify(passwordHash, model.Password);

            if (loginResult) {
                // 로그인 성공 시, 인증 쿠키 발급
                string userData = JsonConvert.SerializeObject(cookieModel);
                SetAuthCookie(userIdx, userData);

                // 메인 페이지 이동
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "아이디 또는 비밀번호가 올바르지 않습니다.");
                // 로그인 실패 시, 기존 페이지 입력값 유지
                return View("Index", model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout() {
            // 쿠키 초기화, 로그인 페이지로 리다이렉션
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Account");
        }


        [HttpGet]
        public ActionResult Register()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string passwordHash = Argon2.Hash(model.Password);

            string query = "INSERT INTO Users(UserId, UserPassword, UserName) VALUES (@Id, @Password, @Name)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                cmd.Parameters.Add("@Id", System.Data.SqlDbType.NVarChar, 30).Value = model.Id;
                cmd.Parameters.Add("@Password", System.Data.SqlDbType.VarChar, 255).Value = passwordHash;
                cmd.Parameters.Add("@Name", System.Data.SqlDbType.NVarChar, 30).Value = model.Name;
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                {
                    ModelState.AddModelError(
                        nameof(model.Id),
                        "이미 사용 중인 아이디입니다."
                    );

                    return View(model);
                }
                return RedirectToAction("Index", "Account");
            }
        }

        [HttpGet]
        public JsonResult CheckId(string id)
        {
            const string query = @"
                    SELECT 1
                    FROM Users 
                    WHERE (@Id = UserId)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Id", System.Data.SqlDbType.NVarChar, 30).Value = string.IsNullOrWhiteSpace(id) ? (object)DBNull.Value : id;

                conn.Open();

                // 읽을 행이 존재하면 true
                bool result = cmd.ExecuteScalar() != null;

                // JsonRequestBehavior.AllowGet: GET 요청에 대해 JSON 응답을 반환하도록 허용
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        private void SetAuthCookie(int userIdx, string userData)
        {
            var cookie = FormsAuthentication.GetAuthCookie(userIdx.ToString(), false);
            var original = FormsAuthentication.Decrypt(cookie.Value);

            var ticket = new FormsAuthenticationTicket(
                original.Version,
                original.Name,
                original.IssueDate,
                original.Expiration,
                original.IsPersistent,
                userData,
                original.CookiePath
            );

            cookie.Value = FormsAuthentication.Encrypt(ticket);
            Response.Cookies.Add(cookie);
        }
    }
}