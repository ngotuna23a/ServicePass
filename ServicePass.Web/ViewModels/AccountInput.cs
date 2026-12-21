using System.ComponentModel.DataAnnotations;

namespace ServicePass.Web.ViewModels;

public class AccountInput
{
    [Required(ErrorMessage = "Hãy nhập email.")]
    [EmailAddress(ErrorMessage = "Email chưa đúng định dạng.")]
    [MaxLength(256, ErrorMessage = "Email tối đa 256 ký tự.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập mật khẩu.")]
    [MaxLength(128, ErrorMessage = "Mật khẩu tối đa 128 ký tự.")]
    public string Password { get; set; } = "";
}
