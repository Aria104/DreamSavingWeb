using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DreamSavingWeb.Models;
using System.ComponentModel.DataAnnotations;

namespace DreamSavingWeb.Pages
{
    public class ChangePasswordModel : PageModel
    {
        private readonly DreamSavingDbContext _context;

        public ChangePasswordModel(DreamSavingDbContext context)
        {
            _context = context;
        }

        // 定義表單需要的欄位
        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "請輸入目前的密碼")]
            [DataType(DataType.Password)]
            public string CurrentPassword { get; set; }

            [Required(ErrorMessage = "請輸入新密碼")]
            [DataType(DataType.Password)]
            [MinLength(6, ErrorMessage = "新密碼至少需要 6 個字元")]
            public string NewPassword { get; set; }

            [Required(ErrorMessage = "請再次輸入新密碼")]
            [DataType(DataType.Password)]
            [Compare("NewPassword", ErrorMessage = "兩次輸入的新密碼不一致")]
            public string ConfirmPassword { get; set; }
        }

        public IActionResult OnGet()
        {
            // 1. 檢查是否登入
            if (HttpContext.Session.GetInt32("UserID") == null)
            {
                return RedirectToPage("./Login");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // 2. 從 Session 抓目前登入的使用者 ID
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToPage("./Login");

            // 3. 從資料庫抓出這位使用者
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return RedirectToPage("./Login");

            // 4. 檢查「舊密碼」是否正確
            // (注意：如果你之前有做密碼加密，這裡也要把 Input.CurrentPassword 加密後再比對)
            if (user.PasswordHash != Input.CurrentPassword)
            {
                ModelState.AddModelError(string.Empty, "目前的密碼輸入錯誤！");
                return Page();
            }

            // 5. 更新密碼
            user.PasswordHash = Input.NewPassword;

            // 6. 存檔
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "密碼修改成功！下次請用新密碼登入。";
            return RedirectToPage("./Index");
        }
    }
}