namespace TaxCalculator
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // 窗体设置
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Text = "个人所得税计算器 v1.0 (累计预扣预缴法)";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.BackColor = System.Drawing.Color.White;

            // 标题
            var lblTitle = CreateLabel("个人所得税计算器", 30, 20, 400, 40, 
                new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Bold),
                System.Drawing.Color.FromArgb(0, 120, 215));
            
            var lblSubtitle = CreateLabel("基于2025年最新税率表（累计预扣预缴法）", 30, 60, 400, 20,
                new System.Drawing.Font("Microsoft YaHei UI", 9F),
                System.Drawing.Color.Gray);


            // 计算模式组
            var grpPeriod = CreateGroupBox("计算模式", 30, 100, 1140, 60);
            
            rbMonthly = CreateRadioButton("简单模式（假设每月相同）", 30, 25, 220, true);
            rbMonthly.CheckedChanged += OnPeriodChanged;
            grpPeriod.Controls.Add(rbMonthly);
            
            rbYearly = CreateRadioButton("详细模式（按月明细计算）", 280, 25, 220, false);
            rbYearly.CheckedChanged += OnPeriodChanged;
            grpPeriod.Controls.Add(rbYearly);

            // === 简单模式面板 ===
            pnlSimpleMode = new System.Windows.Forms.Panel
            {
                Location = new System.Drawing.Point(30, 180),
                Size = new System.Drawing.Size(1140, 540),
                Visible = true
            };

            // 收入信息组
            var grpIncome = CreateGroupBox("收入信息", 0, 0, 1140, 120);
            
            grpIncome.Controls.Add(CreateLabel("月工资：", 30, 35, 100, 25));
            txtSalary = CreateTextBox(140, 32, 180, "0");
            txtSalary.TextChanged += OnInputChanged;
            grpIncome.Controls.Add(txtSalary);
            grpIncome.Controls.Add(CreateLabel("元", 330, 35, 30, 25));
            
            grpIncome.Controls.Add(CreateLabel("月奖金/其他：", 420, 35, 100, 25));
            txtBonus = CreateTextBox(530, 32, 180, "0");
            txtBonus.TextChanged += OnInputChanged;
            grpIncome.Controls.Add(txtBonus);
            grpIncome.Controls.Add(CreateLabel("元", 720, 35, 30, 25));
            
            grpIncome.Controls.Add(CreateLabel("税前总收入：", 30, 75, 100, 25, 
                new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold)));
            lblTotalIncomeValue = CreateLabel("0.00 元", 140, 75, 200, 25,
                new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold),
                System.Drawing.Color.FromArgb(0, 120, 215));
            grpIncome.Controls.Add(lblTotalIncomeValue);

            // 扣除项目组
            var grpDeduction = CreateGroupBox("扣除项目", 0, 140, 1140, 160);
            
            grpDeduction.Controls.Add(CreateLabel("社保扣除（每月）：", 30, 35, 120, 25));
            txtSocialSecurity = CreateTextBox(150, 32, 170, "0");
            txtSocialSecurity.TextChanged += OnInputChanged;
            grpDeduction.Controls.Add(txtSocialSecurity);
            grpDeduction.Controls.Add(CreateLabel("元", 330, 35, 30, 25));
            
            grpDeduction.Controls.Add(CreateLabel("公积金扣除（每月）：", 400, 35, 130, 25));
            txtHousingFund = CreateTextBox(530, 32, 180, "0");
            txtHousingFund.TextChanged += OnInputChanged;
            grpDeduction.Controls.Add(txtHousingFund);
            grpDeduction.Controls.Add(CreateLabel("元", 720, 35, 30, 25));
            
            grpDeduction.Controls.Add(CreateLabel("专项附加扣除（每月）：", 30, 75, 140, 25));
            txtSpecialDeduction = CreateTextBox(170, 72, 150, "0");
            txtSpecialDeduction.TextChanged += OnInputChanged;
            grpDeduction.Controls.Add(txtSpecialDeduction);
            grpDeduction.Controls.Add(CreateLabel("元", 330, 75, 30, 25));
            
            var btnCalculateSD = new System.Windows.Forms.Button
            {
                Text = "💡 计算",
                Location = new System.Drawing.Point(360, 72),
                Size = new System.Drawing.Size(60, 25),
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                BackColor = System.Drawing.Color.FromArgb(240, 240, 240)
            };
            btnCalculateSD.Click += BtnCalculateSpecialDeduction_Click;
            grpDeduction.Controls.Add(btnCalculateSD);
            
            grpDeduction.Controls.Add(CreateLabel("扣除合计：", 30, 115, 100, 25,
                new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold)));
            lblTotalDeductionValue = CreateLabel("0.00 元", 140, 115, 200, 25,
                new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold),
                System.Drawing.Color.FromArgb(192, 0, 0));
            grpDeduction.Controls.Add(lblTotalDeductionValue);

            // 计算结果组
            var grpResult = CreateGroupBox("计算结果", 0, 320, 1140, 180);
            grpResult.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            
            grpResult.Controls.Add(CreateLabel("应纳税所得额：", 30, 35, 120, 25));
            lblTaxableIncomeValue = CreateLabel("0.00 元", 160, 35, 200, 25,
                new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold));
            grpResult.Controls.Add(lblTaxableIncomeValue);
            
            grpResult.Controls.Add(CreateLabel("应纳税额：", 450, 35, 100, 25));
            lblTaxValue = CreateLabel("0.00 元", 560, 35, 200, 25,
                new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold),
                System.Drawing.Color.FromArgb(192, 0, 0));
            grpResult.Controls.Add(lblTaxValue);
            
            grpResult.Controls.Add(CreateLabel("税后收入：", 30, 75, 120, 25));
            lblAfterTaxIncomeValue = CreateLabel("0.00 元", 160, 75, 200, 25,
                new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold),
                System.Drawing.Color.FromArgb(0, 128, 0));
            grpResult.Controls.Add(lblAfterTaxIncomeValue);
            
            grpResult.Controls.Add(CreateLabel("实际税负：", 450, 75, 100, 25));
            lblEffectiveRateValue = CreateLabel("0.00%", 560, 75, 200, 25,
                new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold));
            grpResult.Controls.Add(lblEffectiveRateValue);
            
            grpResult.Controls.Add(CreateLabel("💡 提示：简单模式假设每月收入和扣除相同，计算全年结果；详细模式可按月输入不同数据。", 
                30, 125, 1080, 40, new System.Drawing.Font("Microsoft YaHei UI", 9F), 
                System.Drawing.Color.Gray));

            // 将简单模式的控件添加到面板
            pnlSimpleMode.Controls.AddRange(new System.Windows.Forms.Control[] {
                grpIncome, grpDeduction, grpResult
            });

            // === 详细模式面板 ===
            pnlDetailMode = new System.Windows.Forms.Panel
            {
                Location = new System.Drawing.Point(30, 180),
                Size = new System.Drawing.Size(1140, 580),
                Visible = false
            };

            // 创建DataGridView用于按月输入
            dgvMonthlyDetail = new System.Windows.Forms.DataGridView
            {
                Location = new System.Drawing.Point(0, 0),
                Size = new System.Drawing.Size(1140, 400),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = true,
                ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = System.Drawing.Color.White
            };

            // 添加列
            dgvMonthlyDetail.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "Month", HeaderText = "月份", ReadOnly = true, Width = 60 });
            dgvMonthlyDetail.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "Salary", HeaderText = "工资", Width = 100 });
            dgvMonthlyDetail.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "Bonus", HeaderText = "奖金", Width = 100 });
            dgvMonthlyDetail.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "Overtime", HeaderText = "加班费", Width = 100 });
            dgvMonthlyDetail.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "SocialSecurity", HeaderText = "社保扣除", Width = 100 });
            dgvMonthlyDetail.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "HousingFund", HeaderText = "公积金扣除", Width = 100 });
            dgvMonthlyDetail.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "SpecialDeduction", HeaderText = "专项扣除", Width = 100 });
            dgvMonthlyDetail.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "MonthlyTax", HeaderText = "当月税额", ReadOnly = true, Width = 100 });
            dgvMonthlyDetail.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "TakeHome", HeaderText = "税后收入", ReadOnly = true, Width = 100 });
            
            // 添加详细按钮列
            var btnColumn = new System.Windows.Forms.DataGridViewButtonColumn
            {
                Name = "DetailButton",
                HeaderText = "详细",
                Text = "查看",
                UseColumnTextForButtonValue = true,
                Width = 60
            };
            dgvMonthlyDetail.Columns.Add(btnColumn);

            // 初始化12个月的数据
            for (int i = 1; i <= 12; i++)
            {
                dgvMonthlyDetail.Rows.Add(i + "月", "0", "0", "0", "0", "0", "0", "0.00", "0.00", "查看");
            }

            dgvMonthlyDetail.CellValueChanged += OnDetailCellValueChanged;
            dgvMonthlyDetail.CellContentClick += OnDetailCellContentClick;
            pnlDetailMode.Controls.Add(dgvMonthlyDetail);

            // 快捷操作按钮
            var btnApplyFirstMonth = new System.Windows.Forms.Button
            {
                Text = "📋 应用1月数据到全年",
                Location = new System.Drawing.Point(0, 410),
                Size = new System.Drawing.Size(180, 35),
                BackColor = System.Drawing.Color.FromArgb(0, 120, 215),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold)
            };
            btnApplyFirstMonth.Click += BtnApplyFirstMonth_Click;
            pnlDetailMode.Controls.Add(btnApplyFirstMonth);

            var btnReset = new System.Windows.Forms.Button
            {
                Text = "🔄 重置所有数据",
                Location = new System.Drawing.Point(200, 410),
                Size = new System.Drawing.Size(150, 35),
                BackColor = System.Drawing.Color.FromArgb(220, 220, 220),
                ForeColor = System.Drawing.Color.Black,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Font = new System.Drawing.Font("Microsoft YaHei UI", 9F)
            };
            btnReset.Click += BtnReset_Click;
            pnlDetailMode.Controls.Add(btnReset);

            // 详细模式的汇总信息
            var grpDetailSummary = CreateGroupBox("年度汇总", 0, 460, 1140, 120);
            grpDetailSummary.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);

            grpDetailSummary.Controls.Add(CreateLabel("全年总收入：", 30, 30, 120, 25));
            lblDetailTotalIncome = CreateLabel("0.00 元", 150, 30, 150, 25,
                new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold),
                System.Drawing.Color.FromArgb(0, 120, 215));
            grpDetailSummary.Controls.Add(lblDetailTotalIncome);

            grpDetailSummary.Controls.Add(CreateLabel("全年总扣除：", 320, 30, 120, 25));
            lblDetailTotalDeduction = CreateLabel("0.00 元", 440, 30, 150, 25,
                new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold),
                System.Drawing.Color.FromArgb(192, 0, 0));
            grpDetailSummary.Controls.Add(lblDetailTotalDeduction);

            grpDetailSummary.Controls.Add(CreateLabel("全年应纳税额：", 610, 30, 120, 25));
            lblDetailTotalTax = CreateLabel("0.00 元", 730, 30, 150, 25,
                new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold),
                System.Drawing.Color.FromArgb(192, 0, 0));
            grpDetailSummary.Controls.Add(lblDetailTotalTax);

            grpDetailSummary.Controls.Add(CreateLabel("全年税后收入：", 30, 70, 120, 25));
            lblDetailTotalTakeHome = CreateLabel("0.00 元", 150, 70, 150, 25,
                new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold),
                System.Drawing.Color.FromArgb(0, 128, 0));
            grpDetailSummary.Controls.Add(lblDetailTotalTakeHome);

            grpDetailSummary.Controls.Add(CreateLabel("实际税负：", 320, 70, 120, 25));
            lblDetailEffectiveRate = CreateLabel("0.00%", 440, 70, 150, 25,
                new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold));
            grpDetailSummary.Controls.Add(lblDetailEffectiveRate);

            pnlDetailMode.Controls.Add(grpDetailSummary);

            // 添加所有控件到窗体
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblTitle, lblSubtitle, grpPeriod, pnlSimpleMode, pnlDetailMode
            });

            this.ResumeLayout(false);
        }

        // 辅助方法
        private System.Windows.Forms.Label CreateLabel(string text, int x, int y, int width, int height,
            System.Drawing.Font font = null, System.Drawing.Color? color = null)
        {
            var label = new System.Windows.Forms.Label
            {
                Text = text,
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(width, height),
                Font = font ?? this.Font
            };
            if (color.HasValue)
                label.ForeColor = color.Value;
            return label;
        }

        private System.Windows.Forms.TextBox CreateTextBox(int x, int y, int width, string defaultValue = "")
        {
            return new System.Windows.Forms.TextBox
            {
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(width, 25),
                Text = defaultValue
            };
        }

        private System.Windows.Forms.RadioButton CreateRadioButton(string text, int x, int y, int width, bool isChecked)
        {
            return new System.Windows.Forms.RadioButton
            {
                Text = text,
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(width, 25),
                Checked = isChecked
            };
        }

        private System.Windows.Forms.GroupBox CreateGroupBox(string text, int x, int y, int width, int height)
        {
            return new System.Windows.Forms.GroupBox
            {
                Text = text,
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(width, height)
            };
        }

        // 控件声明
        private System.Windows.Forms.RadioButton rbMonthly;
        private System.Windows.Forms.RadioButton rbYearly;
        
        // 简单模式控件
        private System.Windows.Forms.Panel pnlSimpleMode;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.TextBox txtBonus;
        private System.Windows.Forms.TextBox txtSocialSecurity;
        private System.Windows.Forms.TextBox txtHousingFund;
        private System.Windows.Forms.TextBox txtSpecialDeduction;
        private System.Windows.Forms.Label lblTotalIncomeValue;
        private System.Windows.Forms.Label lblTotalDeductionValue;
        private System.Windows.Forms.Label lblTaxableIncomeValue;
        private System.Windows.Forms.Label lblTaxValue;
        private System.Windows.Forms.Label lblAfterTaxIncomeValue;
        private System.Windows.Forms.Label lblEffectiveRateValue;
        
        // 详细模式控件
        private System.Windows.Forms.Panel pnlDetailMode;
        private System.Windows.Forms.DataGridView dgvMonthlyDetail;
        private System.Windows.Forms.Label lblDetailTotalIncome;
        private System.Windows.Forms.Label lblDetailTotalDeduction;
        private System.Windows.Forms.Label lblDetailTotalTax;
        private System.Windows.Forms.Label lblDetailTotalTakeHome;
        private System.Windows.Forms.Label lblDetailEffectiveRate;
    }
}

