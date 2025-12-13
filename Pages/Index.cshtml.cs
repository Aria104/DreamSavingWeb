using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DreamSavingWeb.Models;

namespace DreamSavingWeb.Pages
{
    public class IndexModel : PageModel
    {
        private readonly DreamSavingDbContext _context;

        public IndexModel(DreamSavingDbContext context)
        {
            _context = context;
        }

        // 用來放從資料庫抓出來的夢想清單
        public IList<Dream> Dreams { get; set; } = default!;

        //  修改 1: 回傳型態從 Task 改成 Task<IActionResult>，才能做跳轉
        public async Task<IActionResult> OnGetAsync()
        {
            // 修改 2: 加入守門員檢查 (Session)
            // 檢查現在有沒有人登入？(有沒有 UserID)
            int? userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                // 沒登入 -> 踢去登入頁面
                return RedirectToPage("./Login");
            }

            // 3. 通過檢查，才去資料庫抓資料
            if (_context.Dreams != null)
            {
                Dreams = await _context.Dreams
                    .Include(d => d.SavingRecords)
                    .Where(d => d.UserId == userId)
                    .ToListAsync();
            }

            return Page(); // 顯示網頁
        }

        // 2. 刪除資料 (維持原本的程式碼，不用動)
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var dream = await _context.Dreams.FindAsync(id);

            if (dream != null)
            {
                // 因為資料庫有外鍵關聯，必須先刪除相關的存款紀錄
                var records = _context.SavingRecords.Where(r => r.DreamId == id);
                _context.SavingRecords.RemoveRange(records);

                // 再刪除夢想本身
                _context.Dreams.Remove(dream);
                await _context.SaveChangesAsync();
            }

            // 刪除完後，重新載入頁面
            return RedirectToPage();
        }
    }
}