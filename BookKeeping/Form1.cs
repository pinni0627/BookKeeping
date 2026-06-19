using ExpenseTracker;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookKeeping
{
    public partial class Form1 : Form
    {
        private bool isUnsaved = false;
        private string defaultFilePath = "expenses.csv";
        private string currentFilePath = "";
        private List<ExpenseRecord> records = new List<ExpenseRecord>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbType.Items.Clear();
            cbType.Items.AddRange(new string[] { "支出", "收入" });
            cbType.SelectedIndex = 0;

            cbCategory.Items.Clear();
            cbCategory.Items.AddRange(new string[] { "餐飲", "房租", "保健品", "遊戲娛樂", "交通通勤", "日常用品", "薪資", "其他" });
            cbCategory.SelectedIndex = 0;

            dtpMonthFilter.Format = DateTimePickerFormat.Custom;
            dtpMonthFilter.CustomFormat = "yyyy 年 MM 月";

            dgvExpenses.ColumnCount = 5;
            dgvExpenses.Columns[0].Name = "日期";
            dgvExpenses.Columns[1].Name = "類型";
            dgvExpenses.Columns[2].Name = "分類";
            dgvExpenses.Columns[3].Name = "金額";
            dgvExpenses.Columns[4].Name = "備註";
            dgvExpenses.AllowUserToAddRows = false;

            dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAmount.Text, out int amount))
            {
                MessageBox.Show("金額請輸入整數數字", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            amount = Math.Abs(amount);
            string selectedType = cbType.SelectedItem.ToString();
            if (selectedType == "支出") amount = -amount;

            var record = new ExpenseRecord
            {
                Date = dateTimePicker1.Value.ToString("yyyy-MM-dd"),
                Type = selectedType,
                Category = cbCategory.SelectedItem.ToString(),
                Amount = amount,
                Note = txtNote.Text
            };

            records.Add(record);
            UpdateGrid();
            isUnsaved = true;

            btnClear_Click(null, null);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAmount.Clear();
            txtNote.Clear();
            dateTimePicker1.Value = DateTime.Now;
            if (cbType.Items.Count > 0) cbType.SelectedIndex = 0;
            if (cbCategory.Items.Count > 0) cbCategory.SelectedIndex = 0;
        }

        private void dtpMonthFilter_ValueChanged(object sender, EventArgs e)
        {
            UpdateGrid();
        }
        private void UpdateGrid()
        {
            dgvExpenses.Rows.Clear();
            string targetMonth = dtpMonthFilter.Value.ToString("yyyy-MM");
            records = records.OrderBy(r => r.Date).ToList();
            var monthRecords = records.Where(r => r.Date.StartsWith(targetMonth)).ToList();

            foreach (var r in monthRecords)
            {
                int rowIndex = dgvExpenses.Rows.Add(r.Date, r.Type, r.Category, r.Amount, r.Note);

                dgvExpenses.Rows[rowIndex].Tag = r;
            }

            dgvExpenses.ClearSelection();
            btnDelete.Enabled = false;
        }
        private void SaveData(string path)
        {
            using (StreamWriter sw = new StreamWriter(path, false, System.Text.Encoding.UTF8))
            {
                sw.WriteLine("Date,Type,Category,Amount,Note");
                foreach (var r in records)
                {
                    sw.WriteLine($"{r.Date},{r.Type},{r.Category},{r.Amount},{r.Note}");
                }
            }
        }

        private void LoadData(string path)
        {
            if (!File.Exists(path)) return;
            records.Clear();
            string[] lines = File.ReadAllLines(path);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(',');
                if (parts.Length == 5)
                {
                    records.Add(new ExpenseRecord { Date = parts[0], Type = parts[1], Category = parts[2], Amount = int.Parse(parts[3]), Note = parts[4] });
                }
            }
            UpdateGrid();
        }

        private void 儲存新檔SToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "CSV 檔案 (*.csv)|*.csv";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                SaveData(saveFileDialog1.FileName);
                currentFilePath = saveFileDialog1.FileName;
                isUnsaved = false;

                MessageBox.Show("資料匯出成功！");
            }
        }

        private void 開啟舊檔OToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool merge = false;

            if (isUnsaved)
            {
                DialogResult result = MessageBox.Show(
                    "畫面上目前有尚未存檔的新紀錄！\n\n請問是否要將這些新紀錄「加入」即將開啟的舊檔中？\n\n► 按【是】：保留新紀錄，並與舊檔合併\n► 按【否】：刪除新紀錄，直接載入舊檔\n► 按【取消】：中斷操作",
                    "合併確認",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    merge = true;
                }
                else if (result == DialogResult.No)
                {
                    merge = false;
                }
                else
                {
                    return;
                }
            }

            openFileDialog1.Filter = "CSV 檔案 (*.csv)|*.csv";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialog1.FileName;

                if (!merge)
                {
                    records.Clear();
                }

                string[] lines = File.ReadAllLines(currentFilePath);
                for (int i = 1; i < lines.Length; i++)
                {
                    string[] parts = lines[i].Split(',');
                    if (parts.Length == 5)
                    {
                        records.Add(new ExpenseRecord
                        {
                            Date = parts[0],
                            Type = parts[1],
                            Category = parts[2],
                            Amount = int.Parse(parts[3]),
                            Note = parts[4]
                        });
                    }
                }

                UpdateGrid();

                if (merge)
                {
                   isUnsaved = true;
                    MessageBox.Show("舊檔資料已成功載入，與新紀錄合併\n\n記得儲存喔", "合併成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    isUnsaved = false;
                    MessageBox.Show("資料讀取成功！", "讀取成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void 離開EToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void 收支統計ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string targetMonth = dtpMonthFilter.Value.ToString("yyyy-MM");
            var monthRecords = records.Where(r => r.Date.StartsWith(targetMonth)).ToList();

            if (monthRecords.Count == 0)
            {
                MessageBox.Show($"【{targetMonth}】 沒有紀錄", "統計結果");
                return;
            }

            int income = monthRecords.Where(r => r.Amount > 0).Sum(r => r.Amount);
            int expense = monthRecords.Where(r => r.Amount < 0).Sum(r => r.Amount);
            int net = income + expense;

            MessageBox.Show($"【{targetMonth} 收支統計】\n\n總收入： +{income}\n總支出： {expense}\n==============\n本月結餘： {net}", "月份統計");
        }

        private void 搜尋ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchForm searchWindow = new SearchForm(dgvExpenses);
            searchWindow.Show();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.CurrentRow != null)
            {
                var itemToRemove = dgvExpenses.CurrentRow.Tag as ExpenseRecord;

                if (itemToRemove != null)
                {
                    records.Remove(itemToRemove);
                    UpdateGrid();

                    isUnsaved = true;
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isUnsaved)
            {
                DialogResult result = MessageBox.Show(
                    "您有尚未存檔的新紀錄\n\n離開前要先儲存嗎？\n\n► 【是】：儲存變更\n► 【否】：直接刪除並離開\n► 【取消】：留在目前畫面",
                    "未存檔警告",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    儲存VToolStripMenuItem_Click(null, null);
                    if (isUnsaved) e.Cancel = true;
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
                // 選【否】就會什麼都不做，讓視窗直接關閉 (未存檔的資料就刪掉了)
            }
        }

        private void dgvExpenses_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count > 0 || dgvExpenses.SelectedCells.Count > 0)
            {
                btnDelete.Enabled = true;
            }
            else
            {
                btnDelete.Enabled = false;
            }
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            string newCategory = cbCategory.Text.Trim();

            if (string.IsNullOrEmpty(newCategory))
            {
                MessageBox.Show("請先在分類選單輸入要新增的名稱！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbCategory.Items.Contains(newCategory))
            {
                MessageBox.Show("這個分類已經在選單", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            cbCategory.Items.Add(newCategory);

            cbCategory.SelectedItem = newCategory;
            MessageBox.Show($"已成功將「{newCategory}」加入分類選單", "新增成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            string targetCategory = cbCategory.Text.Trim();

            if (string.IsNullOrEmpty(targetCategory))
            {
                MessageBox.Show("請先選擇要刪除的分類", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!cbCategory.Items.Contains(targetCategory))
            {
                MessageBox.Show("這個分類不在清單中，無法刪除", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show($"確定要從清單中永久刪除「{targetCategory}」這個分類嗎？", "刪除分類", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                cbCategory.Items.Remove(targetCategory);

                cbCategory.Text = "";

                if (cbCategory.Items.Count > 0)
                {
                    cbCategory.SelectedIndex = 0;
                }

                MessageBox.Show("分類已成功刪除", "刪除成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void 儲存VToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                儲存新檔SToolStripMenuItem_Click(null, null);
            }
            else
            {
                SaveData(currentFilePath);
                isUnsaved = false;
                MessageBox.Show("檔案已儲存", "儲存成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
    public class ExpenseRecord
    {
        public string Date { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public int Amount { get; set; }
        public string Note { get; set; }
    }
}
