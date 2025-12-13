using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DreamSavingWeb.Models;

namespace DreamSavingWeb.Pages
{
    public class LoginModel : PageModel
    {
        private readonly DreamSavingDbContext _context;

        public LoginModel(DreamSavingDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // 1. 去資料庫找有沒有這個人
            // (注意：這只是簡易教學，實際專案密碼應該要加密)
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == Username && u.PasswordHash == Password);

            if (user == null)
            {
                // 找不到人，顯示錯誤
                ErrorMessage = "帳號或密碼錯誤，請重新輸入！";
                return Page();
            }

            // 2. 登入成功，把 UserID 記在 Session 裡
            HttpContext.Session.SetInt32("UserID", user.UserId);
            HttpContext.Session.SetString("UserName", user.Username);

            // 3. 跳轉回首頁
            return RedirectToPage("./Index");
        }

        // 新增這個登出功能
        public IActionResult OnGetLogout()
        {
            // 1. 清除所有 Session (忘記使用者是誰)
            HttpContext.Session.Clear();

            // 2. 跳轉回登入頁
            return RedirectToPage("/Login");
        }
    }
}
