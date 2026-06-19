namespace BookKeeping
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDeleteCategory = new System.Windows.Forms.Button();
            this.btnAddCategory = new System.Windows.Forms.Button();
            this.cbType = new System.Windows.Forms.ComboBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.cbCategory = new System.Windows.Forms.ComboBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.檔案ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.開啟舊檔OToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.儲存新檔SToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.儲存VToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.離開EToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.檢視VToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.收支統計ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.搜尋ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dtpMonthFilter = new System.Windows.Forms.DateTimePicker();
            this.dgvExpenses = new System.Windows.Forms.DataGridView();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).BeginInit();
            this.SuspendLayout();
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(2, 26);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(231, 26);
            this.dateTimePicker1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnDeleteCategory);
            this.panel1.Controls.Add(this.btnAddCategory);
            this.panel1.Controls.Add(this.cbType);
            this.panel1.Controls.Add(this.btnClear);
            this.panel1.Controls.Add(this.btnDelete);
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.txtNote);
            this.panel1.Controls.Add(this.txtAmount);
            this.panel1.Controls.Add(this.cbCategory);
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(237, 316);
            this.panel1.TabIndex = 1;
            // 
            // btnDeleteCategory
            // 
            this.btnDeleteCategory.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnDeleteCategory.Location = new System.Drawing.Point(212, 54);
            this.btnDeleteCategory.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDeleteCategory.Name = "btnDeleteCategory";
            this.btnDeleteCategory.Size = new System.Drawing.Size(23, 24);
            this.btnDeleteCategory.TabIndex = 9;
            this.btnDeleteCategory.Text = "-";
            this.btnDeleteCategory.UseVisualStyleBackColor = true;
            this.btnDeleteCategory.Click += new System.EventHandler(this.btnDeleteCategory_Click);
            // 
            // btnAddCategory
            // 
            this.btnAddCategory.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnAddCategory.Location = new System.Drawing.Point(188, 54);
            this.btnAddCategory.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAddCategory.Name = "btnAddCategory";
            this.btnAddCategory.Size = new System.Drawing.Size(23, 24);
            this.btnAddCategory.TabIndex = 8;
            this.btnAddCategory.Text = "+";
            this.btnAddCategory.UseVisualStyleBackColor = true;
            this.btnAddCategory.Click += new System.EventHandler(this.btnAddCategory_Click);
            // 
            // cbType
            // 
            this.cbType.FormattingEnabled = true;
            this.cbType.Location = new System.Drawing.Point(20, 88);
            this.cbType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbType.Name = "cbType";
            this.cbType.Size = new System.Drawing.Size(79, 26);
            this.cbType.TabIndex = 7;
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnClear.Location = new System.Drawing.Point(103, 142);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(56, 23);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "清除";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnDelete.Location = new System.Drawing.Point(176, 192);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(56, 23);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "刪除";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnAdd.Location = new System.Drawing.Point(176, 142);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(56, 23);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "新增";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtNote
            // 
            this.txtNote.Location = new System.Drawing.Point(103, 114);
            this.txtNote.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(131, 26);
            this.txtNote.TabIndex = 3;
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(103, 87);
            this.txtAmount.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(131, 26);
            this.txtAmount.TabIndex = 2;
            // 
            // cbCategory
            // 
            this.cbCategory.FormattingEnabled = true;
            this.cbCategory.Location = new System.Drawing.Point(2, 54);
            this.cbCategory.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbCategory.Name = "cbCategory";
            this.cbCategory.Size = new System.Drawing.Size(186, 26);
            this.cbCategory.TabIndex = 1;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.檔案ToolStripMenuItem,
            this.檢視VToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(237, 24);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 檔案ToolStripMenuItem
            // 
            this.檔案ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.開啟舊檔OToolStripMenuItem,
            this.儲存新檔SToolStripMenuItem,
            this.儲存VToolStripMenuItem,
            this.離開EToolStripMenuItem});
            this.檔案ToolStripMenuItem.Name = "檔案ToolStripMenuItem";
            this.檔案ToolStripMenuItem.Size = new System.Drawing.Size(57, 20);
            this.檔案ToolStripMenuItem.Text = "檔案(&F)";
            // 
            // 開啟舊檔OToolStripMenuItem
            // 
            this.開啟舊檔OToolStripMenuItem.Name = "開啟舊檔OToolStripMenuItem";
            this.開啟舊檔OToolStripMenuItem.Size = new System.Drawing.Size(140, 22);
            this.開啟舊檔OToolStripMenuItem.Text = "開啟舊檔(&O)";
            this.開啟舊檔OToolStripMenuItem.Click += new System.EventHandler(this.開啟舊檔OToolStripMenuItem_Click);
            // 
            // 儲存新檔SToolStripMenuItem
            // 
            this.儲存新檔SToolStripMenuItem.Name = "儲存新檔SToolStripMenuItem";
            this.儲存新檔SToolStripMenuItem.Size = new System.Drawing.Size(140, 22);
            this.儲存新檔SToolStripMenuItem.Text = "另存新檔(&S)";
            this.儲存新檔SToolStripMenuItem.Click += new System.EventHandler(this.儲存新檔SToolStripMenuItem_Click);
            // 
            // 儲存VToolStripMenuItem
            // 
            this.儲存VToolStripMenuItem.Name = "儲存VToolStripMenuItem";
            this.儲存VToolStripMenuItem.Size = new System.Drawing.Size(140, 22);
            this.儲存VToolStripMenuItem.Text = "儲存(&V)";
            this.儲存VToolStripMenuItem.Click += new System.EventHandler(this.儲存VToolStripMenuItem_Click);
            // 
            // 離開EToolStripMenuItem
            // 
            this.離開EToolStripMenuItem.Name = "離開EToolStripMenuItem";
            this.離開EToolStripMenuItem.Size = new System.Drawing.Size(140, 22);
            this.離開EToolStripMenuItem.Text = "離開(&E)";
            this.離開EToolStripMenuItem.Click += new System.EventHandler(this.離開EToolStripMenuItem_Click);
            // 
            // 檢視VToolStripMenuItem
            // 
            this.檢視VToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.收支統計ToolStripMenuItem,
            this.搜尋ToolStripMenuItem});
            this.檢視VToolStripMenuItem.Name = "檢視VToolStripMenuItem";
            this.檢視VToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.檢視VToolStripMenuItem.Text = "檢視(&V)";
            // 
            // 收支統計ToolStripMenuItem
            // 
            this.收支統計ToolStripMenuItem.Name = "收支統計ToolStripMenuItem";
            this.收支統計ToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.收支統計ToolStripMenuItem.Text = "當月收支統計(&A)";
            this.收支統計ToolStripMenuItem.Click += new System.EventHandler(this.收支統計ToolStripMenuItem_Click);
            // 
            // 搜尋ToolStripMenuItem
            // 
            this.搜尋ToolStripMenuItem.Name = "搜尋ToolStripMenuItem";
            this.搜尋ToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.搜尋ToolStripMenuItem.Text = "搜尋(&K)";
            this.搜尋ToolStripMenuItem.Click += new System.EventHandler(this.搜尋ToolStripMenuItem_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dtpMonthFilter);
            this.panel2.Controls.Add(this.dgvExpenses);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(237, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(559, 316);
            this.panel2.TabIndex = 1;
            // 
            // dtpMonthFilter
            // 
            this.dtpMonthFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.dtpMonthFilter.Location = new System.Drawing.Point(0, 0);
            this.dtpMonthFilter.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpMonthFilter.Name = "dtpMonthFilter";
            this.dtpMonthFilter.ShowUpDown = true;
            this.dtpMonthFilter.Size = new System.Drawing.Size(559, 22);
            this.dtpMonthFilter.TabIndex = 8;
            this.dtpMonthFilter.ValueChanged += new System.EventHandler(this.dtpMonthFilter_ValueChanged);
            // 
            // dgvExpenses
            // 
            this.dgvExpenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExpenses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvExpenses.Location = new System.Drawing.Point(0, 0);
            this.dgvExpenses.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvExpenses.Name = "dgvExpenses";
            this.dgvExpenses.RowHeadersWidth = 51;
            this.dgvExpenses.RowTemplate.Height = 27;
            this.dgvExpenses.Size = new System.Drawing.Size(559, 316);
            this.dgvExpenses.TabIndex = 7;
            this.dgvExpenses.SelectionChanged += new System.EventHandler(this.dgvExpenses_SelectionChanged);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微軟正黑體", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(59, 117);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 19);
            this.label1.TabIndex = 10;
            this.label1.Text = "備註";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(796, 316);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.ComboBox cbCategory;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dgvExpenses;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.ToolStripMenuItem 檔案ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 開啟舊檔OToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 儲存新檔SToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 離開EToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ToolStripMenuItem 檢視VToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 收支統計ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 搜尋ToolStripMenuItem;
        private System.Windows.Forms.ComboBox cbType;
        private System.Windows.Forms.DateTimePicker dtpMonthFilter;
        private System.Windows.Forms.Button btnAddCategory;
        private System.Windows.Forms.Button btnDeleteCategory;
        private System.Windows.Forms.ToolStripMenuItem 儲存VToolStripMenuItem;
        private System.Windows.Forms.Label label1;
    }
}

