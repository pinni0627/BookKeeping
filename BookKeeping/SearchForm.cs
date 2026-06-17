using System;
using System.Windows.Forms;

namespace ExpenseTracker // 請注意：這裡的 Namespace 必須跟你主程式(Form1)一樣
{
    public partial class SearchForm : Form
    {
        private DataGridView mainDgv;
        private int currentIndex = -1;

        // 修改建構子，讓它在開啟時接收主畫面的 DataGridView
        public SearchForm(DataGridView dgv)
        {
            InitializeComponent();
            mainDgv = dgv;
        }

        // 核心搜尋邏輯 (step: 1 代表向下, -1 代表向上)
        private void FindMatch(int step)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword)) return;

            int rowCount = mainDgv.Rows.Count;
            // 如果表格沒資料，就不執行
            if (rowCount == 0 || (mainDgv.AllowUserToAddRows && rowCount == 1)) return;

            // 如果還沒開始搜尋，先從目前選取的列開始
            if (currentIndex == -1 && mainDgv.CurrentRow != null)
            {
                currentIndex = mainDgv.CurrentRow.Index;
            }
            else if (currentIndex == -1)
            {
                currentIndex = 0;
            }

            int startIndex = currentIndex;
            bool found = false;

            // 走訪所有資料列尋找關鍵字
            for (int i = 0; i < rowCount; i++)
            {
                // 計算下一個索引值，並利用餘數運算達成「循環搜尋」
                currentIndex = (currentIndex + step + rowCount) % rowCount;

                // 跳過最後一行空白的新增列
                if (mainDgv.Rows[currentIndex].IsNewRow) continue;

                // 檢查該列的所有欄位是否包含關鍵字
                foreach (DataGridViewCell cell in mainDgv.Rows[currentIndex].Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().Contains(keyword))
                    {
                        // 找到的話，清除原本的反白，並將找到的這一列反白
                        mainDgv.ClearSelection();
                        mainDgv.Rows[currentIndex].Selected = true;
                        // 強制表格捲動到找到的那一列，確保使用者看得到
                        mainDgv.CurrentCell = mainDgv.Rows[currentIndex].Cells[0];
                        found = true;
                        break;
                    }
                }

                if (found) break; // 找到一個就停下來，等使用者按下一步
            }

            if (!found)
            {
                MessageBox.Show("找不到包含此關鍵字的紀錄！", "搜尋結束", MessageBoxButtons.OK, MessageBoxIcon.Information);
                currentIndex = startIndex; // 找不到就恢復原本的索引
            }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            FindMatch(-1);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            FindMatch(1);
        }
    }
}