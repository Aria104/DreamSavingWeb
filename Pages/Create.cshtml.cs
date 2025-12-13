using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DreamSavingWeb.Models;

namespace DreamSavingWeb.Pages
{
    public class CreateModel : PageModel
    {
        private readonly DreamSavingDbContext _context;

        public CreateModel(DreamSavingDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Dream Dream { get; set; } = default!;

        // 當使用者按下「建立」按鈕時執行
        public async Task<IActionResult> OnPostAsync()
        {
            // 🟢 1. 【新增】檢查年份是否太遠 (限制 4 位數年份)
            if (Dream.Deadline.Year > 2100)
            {
                ModelState.AddModelError("Dream.Deadline", "夢想期限太遠了吧！請設定在 2100 年以前。");
                return Page(); // 停在原頁面顯示錯誤
            }

            // 🟢 2. 【新增】檢查是否設成過去的時間
            if (Dream.Deadline < DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError("Dream.Deadline", "期限不能設定在過去喔！");
                return Page();
            }

            // 3. 從 Session 抓出目前是誰登入
            int? userId = HttpContext.Session.GetInt32("UserID");

            // 安全檢查：如果沒登入（例如 Session 過期），踢回登入頁
            if (userId == null)
            {
                return RedirectToPage("./Login");
            }

            // 4. 補上預設值 (保留你原本的寫法 UserId)
            Dream.UserId = userId.Value;
            Dream.CreatedAt = DateTime.Now;
            Dream.Status = 0; // 0 代表進行中

            _context.Dreams.Add(Dream);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index"); // 新增完跳回首頁
        }
    }
}