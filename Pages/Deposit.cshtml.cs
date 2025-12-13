using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore; // 1. 記得要有這行，才能用 Include
using DreamSavingWeb.Models;

namespace DreamSavingWeb.Pages
{
    public class DepositModel : PageModel
    {
        private readonly DreamSavingDbContext _context;

        public DepositModel(DreamSavingDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Dream Dream { get; set; } = default!;

        [BindProperty]
        public decimal Amount { get; set; } // 讓使用者輸入金額

        // 當使用者點進來時，抓取原本的夢想資料
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Dream = await _context.Dreams.FindAsync(id);
            if (Dream == null) return NotFound();
            return Page();
        }

        // 當使用者按下「確認存入」
        public async Task<IActionResult> OnPostAsync(int id)
        {
            // 2. 改用 Include，把這個夢想的「過去存款紀錄」也一起抓出來（為了算進度）
            var dream = await _context.Dreams
                .Include(d => d.SavingRecords)
                .FirstOrDefaultAsync(m => m.DreamId == id);

            if (dream == null) return NotFound();

            // 3. 【防呆檢查】金額必須大於 0
            if (Amount <= 0)
            {
                // 增加錯誤訊息
                ModelState.AddModelError("Amount", "金額必須大於 0 元！");

                //  因為要停留在原頁面，必須把 Dream 資料塞回去，不然網頁標題會變空白或報錯
                Dream = dream;
                return Page();
            }

            // 4. 新增一筆存款紀錄
            var record = new SavingRecord
            {
                DreamId = id,
                Amount = Amount,
                SavedAt = DateTime.Now,
                Note = "網頁存入"
            };

            // 將新紀錄加到資料庫
            _context.SavingRecords.Add(record);
            await _context.SaveChangesAsync();

            // 5. 【達成率檢查】計算總金額 (包含剛剛存的那筆)
            // 為了確保計算準確，我們直接查詢資料庫這個夢想的所有存款總和
            var totalSaved = await _context.SavingRecords
                                    .Where(r => r.DreamId == id)
                                    .SumAsync(r => r.Amount);

            // 如果總存額 >= 目標金額
            if (totalSaved >= dream.TargetAmount)
            {
                // 設定恭喜訊息 (這個訊息會傳遞到首頁顯示一次)
                TempData["SuccessMessage"] = $" 恭喜！你的「{dream.DreamName}」已經存到目標金額囉！太強了！";
            }

            // 6. 存完跳回首頁
            return RedirectToPage("./Index");
        }
    }
}