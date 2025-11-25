using System.Drawing;
using System.Windows.Forms;

namespace TaxCalculator
{
    partial class SpecialDeductionForm
    {
        private System.ComponentModel.IContainer components = null;
        private CheckBox chkChildEducation, chkContinuingEducation, chkHousingLoan, chkHousingRent, chkElderlySupport, chkInfantCare;
        private NumericUpDown numChildCount, numInfantCount, numShareAmount;
        private RadioButton rbDegree, rbVocational, rbMajorCity, rbMediumCity, rbSmallCity, rbOnlyChild, rbSharedChild;
        private Label lblTotal;
        private GroupBox grpContinuingEducation, grpHousingRent, grpElderlySupport;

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
            
            this.ClientSize = new Size(700, 680);
            this.Text = "专项附加扣除计算助手";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Font = new Font("Microsoft YaHei UI", 9F);

            // 标题
            var lblTitle = new Label
            {
                Text = "专项附加扣除计算助手",
                Location = new Point(30, 20),
                Size = new Size(400, 30),
                Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215)
            };
            this.Controls.Add(lblTitle);

            var lblSubtitle = new Label
            {
                Text = "根据您的实际情况勾选并填写，系统自动计算扣除总额",
                Location = new Point(30, 50),
                Size = new Size(500, 20),
                ForeColor = Color.Gray
            };
            this.Controls.Add(lblSubtitle);

            int y = 90;

            // 1. 子女教育
            chkChildEducation = new CheckBox
            {
                Text = "子女教育（学前、学历教育）",
                Location = new Point(30, y),
                Size = new Size(250, 25)
            };
            chkChildEducation.CheckedChanged += OnInputChanged;
            this.Controls.Add(chkChildEducation);

            this.Controls.Add(new Label { Text = "子女人数：", Location = new Point(300, y), Size = new Size(80, 25) });
            numChildCount = new NumericUpDown
            {
                Location = new Point(380, y),
                Size = new Size(60, 25),
                Minimum = 0,
                Maximum = 10,
                Value = 1
            };
            numChildCount.ValueChanged += OnInputChanged;
            this.Controls.Add(numChildCount);
            this.Controls.Add(new Label { Text = "× 2000元/月", Location = new Point(450, y), Size = new Size(100, 25), ForeColor = Color.Gray });

            y += 40;

            // 2. 继续教育
            grpContinuingEducation = new GroupBox
            {
                Location = new Point(30, y),
                Size = new Size(640, 80)
            };

            chkContinuingEducation = new CheckBox
            {
                Text = "继续教育",
                Location = new Point(10, 0),
                Size = new Size(150, 25)
            };
            chkContinuingEducation.CheckedChanged += OnInputChanged;
            grpContinuingEducation.Controls.Add(chkContinuingEducation);

            rbDegree = new RadioButton
            {
                Text = "学历（学位）教育 - 400元/月",
                Location = new Point(30, 30),
                Size = new Size(250, 25),
                Checked = true
            };
            rbDegree.CheckedChanged += OnInputChanged;
            grpContinuingEducation.Controls.Add(rbDegree);

            rbVocational = new RadioButton
            {
                Text = "职业资格教育 - 3600元/年（300元/月）",
                Location = new Point(30, 55),
                Size = new Size(350, 25)
            };
            rbVocational.CheckedChanged += OnInputChanged;
            grpContinuingEducation.Controls.Add(rbVocational);

            this.Controls.Add(grpContinuingEducation);
            y += 90;

            // 3. 住房贷款利息
            chkHousingLoan = new CheckBox
            {
                Text = "住房贷款利息（首套房） - 1000元/月",
                Location = new Point(30, y),
                Size = new Size(400, 25)
            };
            chkHousingLoan.CheckedChanged += OnInputChanged;
            this.Controls.Add(chkHousingLoan);

            y += 40;

            // 4. 住房租金
            grpHousingRent = new GroupBox
            {
                Location = new Point(30, y),
                Size = new Size(640, 105)
            };

            chkHousingRent = new CheckBox
            {
                Text = "住房租金",
                Location = new Point(10, 0),
                Size = new Size(150, 25)
            };
            chkHousingRent.CheckedChanged += OnInputChanged;
            grpHousingRent.Controls.Add(chkHousingRent);

            rbMajorCity = new RadioButton
            {
                Text = "直辖市、省会城市、计划单列市 - 1500元/月",
                Location = new Point(30, 30),
                Size = new Size(400, 25),
                Checked = true
            };
            rbMajorCity.CheckedChanged += OnInputChanged;
            grpHousingRent.Controls.Add(rbMajorCity);

            rbMediumCity = new RadioButton
            {
                Text = "人口超过100万的城市 - 1100元/月",
                Location = new Point(30, 55),
                Size = new Size(350, 25)
            };
            rbMediumCity.CheckedChanged += OnInputChanged;
            grpHousingRent.Controls.Add(rbMediumCity);

            rbSmallCity = new RadioButton
            {
                Text = "人口低于100万的城市 - 800元/月",
                Location = new Point(30, 80),
                Size = new Size(350, 25)
            };
            rbSmallCity.CheckedChanged += OnInputChanged;
            grpHousingRent.Controls.Add(rbSmallCity);

            this.Controls.Add(grpHousingRent);
            y += 115;

            // 5. 赡养老人
            grpElderlySupport = new GroupBox
            {
                Location = new Point(30, y),
                Size = new Size(640, 80)
            };

            chkElderlySupport = new CheckBox
            {
                Text = "赡养老人",
                Location = new Point(10, 0),
                Size = new Size(150, 25)
            };
            chkElderlySupport.CheckedChanged += OnInputChanged;
            grpElderlySupport.Controls.Add(chkElderlySupport);

            rbOnlyChild = new RadioButton
            {
                Text = "独生子女 - 3000元/月",
                Location = new Point(30, 30),
                Size = new Size(250, 25),
                Checked = true
            };
            rbOnlyChild.CheckedChanged += OnInputChanged;
            grpElderlySupport.Controls.Add(rbOnlyChild);

            rbSharedChild = new RadioButton
            {
                Text = "非独生子女，分摊金额：",
                Location = new Point(30, 55),
                Size = new Size(180, 25)
            };
            rbSharedChild.CheckedChanged += OnInputChanged;
            grpElderlySupport.Controls.Add(rbSharedChild);

            numShareAmount = new NumericUpDown
            {
                Location = new Point(220, 55),
                Size = new Size(80, 25),
                Minimum = 0,
                Maximum = 1500,
                Value = 1500,
                Increment = 100
            };
            numShareAmount.ValueChanged += OnInputChanged;
            grpElderlySupport.Controls.Add(numShareAmount);

            grpElderlySupport.Controls.Add(new Label { Text = "元/月（不超过1500）", Location = new Point(310, 55), Size = new Size(150, 25), ForeColor = Color.Gray });

            this.Controls.Add(grpElderlySupport);
            y += 90;

            // 6. 婴幼儿照护
            chkInfantCare = new CheckBox
            {
                Text = "婴幼儿照护（3岁以下）",
                Location = new Point(30, y),
                Size = new Size(250, 25)
            };
            chkInfantCare.CheckedChanged += OnInputChanged;
            this.Controls.Add(chkInfantCare);

            this.Controls.Add(new Label { Text = "婴幼儿人数：", Location = new Point(300, y), Size = new Size(90, 25) });
            numInfantCount = new NumericUpDown
            {
                Location = new Point(390, y),
                Size = new Size(60, 25),
                Minimum = 0,
                Maximum = 10,
                Value = 1
            };
            numInfantCount.ValueChanged += OnInputChanged;
            this.Controls.Add(numInfantCount);
            this.Controls.Add(new Label { Text = "× 2000元/月", Location = new Point(460, y), Size = new Size(100, 25), ForeColor = Color.Gray });

            y += 50;

            // 合计显示
            lblTotal = new Label
            {
                Text = "专项附加扣除合计：0.00 元/月",
                Location = new Point(30, y),
                Size = new Size(400, 30),
                Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215)
            };
            this.Controls.Add(lblTotal);

            // 按钮
            var btnConfirm = new Button
            {
                Text = "确定",
                Location = new Point(480, y),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnConfirm.Click += BtnConfirm_Click;
            this.Controls.Add(btnConfirm);

            var btnCancel = new Button
            {
                Text = "取消",
                Location = new Point(570, y),
                Size = new Size(80, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += BtnCancel_Click;
            this.Controls.Add(btnCancel);

            this.ResumeLayout(false);
        }
    }
}

