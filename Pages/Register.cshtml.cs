using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DreamSavingWeb.Models;
using System.ComponentModel.DataAnnotations; // 為了驗證格式

namespace DreamSavingWeb.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly DreamSavingDbContext _context;

        public RegisterModel(DreamSavingDbContext context)
        {
            _context = context;
        }

        // 定義表單欄位
        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        [EmailAddress(ErrorMessage = "請輸入有效的 Email")]
        public string Email { get; set; }

        [BindProperty]
        [MinLength(6, ErrorMessage = "密碼至少要 6 個字")]
        public string Password { get; set; }

        [BindProperty]
        [Compare("Password", ErrorMessage = "兩次密碼輸入不一致")]
        public string ConfirmPassword { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // 1. 檢查帳號是否已經存在
            bool userExists = await _context.Users.AnyAsync(u => u.Username == Username);
            if (userExists)
            {
                ErrorMessage = "這個帳號已經被註冊過了！";
                return Page();
            }

            // 2. 建立新使用者
            var newUser = new User
            {
                Username = Username,
                Email = Email,
                PasswordHash = Password, //  專題方便演示暫存明碼，實際專案建議加密
                CreatedAt = DateTime.Now
            };

            // 3. 寫入資料庫
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            // 4. 註冊成功，跳轉回登入頁
            return RedirectToPage("./Login");
        }
    }
}