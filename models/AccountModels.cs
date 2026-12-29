
using System.ComponentModel.DataAnnotations;

namespace Board.Models
{
    public class RegisterModel
    {
        [Required(ErrorMessage = "아이디를 입력해주세요.")]
        [StringLength(10, ErrorMessage = "아이디는 10자 이하여야 합니다.")]
        public string Id { get; set; }

        [Required(ErrorMessage = "비밀번호를 입력해주세요.")]
        [StringLength(20, ErrorMessage = "비밀번호는 20자 이하여야 합니다.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "비밀번호 확인을 입력해주세요.")]
        [Compare("Password", ErrorMessage = "비밀번호가 일치하지 않습니다.")]
        public string PasswordConfirm { get; set; }

        [Required(ErrorMessage = "이름을 입력해주세요.")]
        [StringLength(5, ErrorMessage = "이름은 5자 이하여야 합니다.")]
        public string Name { get; set; }
    }

    public class LoginModel
    {
        [Required(ErrorMessage = "아이디를 입력해주세요.")]
        public string Id { get; set; }

        [Required(ErrorMessage = "비밀번호를 입력해주세요.")]
        public string Password { get; set; }
    }

    public class CookieModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        
    }
}