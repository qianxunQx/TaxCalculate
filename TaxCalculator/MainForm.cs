using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TaxCalculator.Core;

namespace TaxCalculator
{
    public partial class MainForm : Form
    {
        private readonly Core.TaxCalculator _calculator = new();
        private readonly MonthlyDetailCalculator _detailCalculator = new();
        private readonly TaxConfig _config = TaxConfig.Instance;

        public MainForm()
        {
            InitializeComponent();
            
            Calculate(); // 初始计算
        }

        private void OnInputChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void OnPeriodChanged(object sender, EventArgs e)
        {
            // 切换模式时显示/隐藏对应的面板
            if (rbMonthly.Checked)
            {
                pnlSimpleMode.Visible = true;
                pnlDetailMode.Visible = false;
                Calculate();
            }
            else
            {
                pnlSimpleMode.Visible = false;
                pnlDetailMode.Visible = true;
                CalculateDetailMode();
            }
        }

        private void OnDetailCellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 1 && e.ColumnIndex <= 6)
            {
                CalculateDetailMode();
            }
        }

        private void OnDetailCellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 检查是否点击了详细按钮列
            if (e.RowIndex >= 0 && dgvMonthlyDetail.Columns[e.ColumnIndex].Name == "DetailButton")
            {
                ShowMonthlyDetail(e.RowIndex + 1);
            }
        }

        private void ShowMonthlyDetail(int month)
        {
            try
            {
                // 收集所有月份的数据
                var monthlyInputs = new List<MonthlyInput>();
                for (int i = 0; i < 12; i++)
                {
                    var row = dgvMonthlyDetail.Rows[i];
                    monthlyInputs.Add(new MonthlyInput
                    {
                        Salary = ParseDecimal(row.Cells["Salary"].Value?.ToString() ?? "0"),
                        Bonus = ParseDecimal(row.Cells["Bonus"].Value?.ToString() ?? "0"),
                        Overtime = ParseDecimal(row.Cells["Overtime"].Value?.ToString() ?? "0"),
                        SocialSecurity = ParseDecimal(row.Cells["SocialSecurity"].Value?.ToString() ?? "0"),
                        HousingFund = ParseDecimal(row.Cells["HousingFund"].Value?.ToString() ?? "0"),
                        SpecialDeduction = ParseDecimal(row.Cells["SpecialDeduction"].Value?.ToString() ?? "0")
                    });
                }

                // 计算到指定月份
                var yearlyResult = _detailCalculator.CalculateYearly(monthlyInputs);
                var monthResult = yearlyResult.MonthlyResults[month - 1];
                var currentInput = monthlyInputs[month - 1];

                // 构建详细信息
                var details = new System.Text.StringBuilder();
                details.AppendLine($"═══════════════════════════════════════");
                details.AppendLine($"        {month}月 个人所得税计算详情");
                details.AppendLine($"═══════════════════════════════════════");
                details.AppendLine();
                
                details.AppendLine($"【收入信息】");
                details.AppendLine($"  工资收入：        {currentInput.Salary:N2} 元");
                details.AppendLine($"  奖金收入：        {currentInput.Bonus:N2} 元");
                details.AppendLine($"  加班费收入：      {currentInput.Overtime:N2} 元");
                details.AppendLine($"  ─────────────────────────────────");
                details.AppendLine($"  当月总收入：      {monthResult.MonthlyIncome:N2} 元");
                details.AppendLine();
                
                details.AppendLine($"【扣除信息】");
                details.AppendLine($"  社保扣除：        {currentInput.SocialSecurity:N2} 元");
                details.AppendLine($"  公积金扣除：      {currentInput.HousingFund:N2} 元");
                details.AppendLine($"  专项附加扣除：    {currentInput.SpecialDeduction:N2} 元");
                details.AppendLine($"  基本减除费用：    {_config.Settings.MonthlyStandardDeduction:N2} 元");
                details.AppendLine($"  ─────────────────────────────────");
                details.AppendLine($"  当月总扣除：      {monthResult.MonthlyDeduction + _config.Settings.MonthlyStandardDeduction:N2} 元");
                details.AppendLine();
                
                details.AppendLine($"【累计计算（1月至{month}月）】");
                details.AppendLine($"  累计收入：        {monthResult.CumulativeIncome:N2} 元");
                details.AppendLine($"  累计扣除：        {(monthResult.CumulativeIncome - monthResult.CumulativeTax - monthResult.CumulativeTakeHome):N2} 元");
                
                // 计算累计应纳税所得额
                decimal cumulativeTaxableIncome = 0;
                for (int i = 0; i < month; i++)
                {
                    var input = monthlyInputs[i];
                    decimal income = input.Salary + input.Bonus + input.Overtime;
                    decimal deduction = input.SocialSecurity + input.HousingFund + input.SpecialDeduction;
                    cumulativeTaxableIncome += income - deduction - _config.Settings.MonthlyStandardDeduction;
                }
                cumulativeTaxableIncome = Math.Max(0, cumulativeTaxableIncome);
                
                details.AppendLine($"  累计应纳税所得额：{cumulativeTaxableIncome:N2} 元");
                details.AppendLine();
                
                // 确定适用税率
                var applicableBracket = _config.Settings.YearlyTaxBrackets.FirstOrDefault(b => 
                    cumulativeTaxableIncome >= b.Min && cumulativeTaxableIncome < b.Max);
                
                if (applicableBracket != null)
                {
                    details.AppendLine($"【适用税率】");
                    details.AppendLine($"  税率档次：        {applicableBracket.Min:N0} - {applicableBracket.Max:N0} 元");
                    details.AppendLine($"  适用税率：        {applicableBracket.Rate:P0}");
                    details.AppendLine($"  速算扣除数：      {applicableBracket.QuickDeduction:N2} 元");
                    details.AppendLine();
                }
                
                details.AppendLine($"【税额计算】");
                details.AppendLine($"  累计应纳税额：    {monthResult.CumulativeTax:N2} 元");
                details.AppendLine($"  累计已缴税额：    {(monthResult.CumulativeTax - monthResult.MonthlyTax):N2} 元");
                details.AppendLine($"  ─────────────────────────────────");
                details.AppendLine($"  当月应纳税额：    {monthResult.MonthlyTax:N2} 元");
                details.AppendLine();
                
                details.AppendLine($"【最终结果】");
                details.AppendLine($"  当月税后收入：    {monthResult.TakeHome:N2} 元");
                details.AppendLine($"  累计税后收入：    {monthResult.CumulativeTakeHome:N2} 元");
                details.AppendLine();
                
                details.AppendLine($"═══════════════════════════════════════");
                details.AppendLine($"  计算公式：");
                details.AppendLine($"  当月应纳税额 = 累计应纳税额 - 累计已缴税额");
                details.AppendLine($"  累计应纳税额 = 累计应纳税所得额 × 税率 - 速算扣除数");
                details.AppendLine($"═══════════════════════════════════════");

                // 显示详细信息
                MessageBox.Show(details.ToString(), $"{month}月个税计算详情", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"显示详情时出错：{ex.Message}", "错误", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Calculate()
        {
            try
            {
                // 简单模式：假设每月收入和扣除都相同，计算全年结果
                decimal monthlySalary = ParseDecimal(txtSalary.Text);
                decimal monthlyBonus = ParseDecimal(txtBonus.Text);
                decimal monthlySocialSecurity = ParseDecimal(txtSocialSecurity.Text);
                decimal monthlyHousingFund = ParseDecimal(txtHousingFund.Text);
                decimal monthlySpecialDeduction = ParseDecimal(txtSpecialDeduction.Text);
                
                // 计算全年总额
                decimal yearlyIncome = (monthlySalary + monthlyBonus) * 12;
                decimal yearlySocialSecurity = monthlySocialSecurity * 12;
                decimal yearlyHousingFund = monthlyHousingFund * 12;
                decimal yearlySpecialDeduction = monthlySpecialDeduction * 12;
                decimal yearlyStandardDeduction = _config.Settings.YearlyStandardDeduction;
                
                var input = new TaxInput
                {
                    Salary = yearlyIncome,
                    Bonus = 0, // 已经包含在年收入中
                    SocialSecurity = yearlySocialSecurity,
                    HousingFund = yearlyHousingFund,
                    SpecialDeduction = yearlySpecialDeduction,
                    StandardDeduction = yearlyStandardDeduction
                };

                var result = _calculator.Calculate(input);

                // 更新显示（显示全年数据）
                lblTotalIncomeValue.Text = $"{result.TotalIncome:N2} 元（全年）";
                lblTotalDeductionValue.Text = $"{result.TotalDeduction:N2} 元（全年）";
                lblTaxableIncomeValue.Text = $"{result.TaxableIncome:N2} 元（全年）";
                lblTaxValue.Text = $"{result.Tax:N2} 元（全年）";
                lblAfterTaxIncomeValue.Text = $"{result.AfterTaxIncome:N2} 元（全年）";
                lblEffectiveRateValue.Text = $"{result.EffectiveRate:P2}";
            }
            catch
            {
                // 输入错误时显示默认值
                lblTotalIncomeValue.Text = "0.00 元";
                lblTotalDeductionValue.Text = "0.00 元";
                lblTaxableIncomeValue.Text = "0.00 元";
                lblTaxValue.Text = "0.00 元";
                lblAfterTaxIncomeValue.Text = "0.00 元";
                lblEffectiveRateValue.Text = "0.00%";
            }
        }

        private decimal ParseDecimal(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0m;
            return decimal.TryParse(text, out decimal value) ? Math.Max(0, value) : 0m;
        }


        private void CalculateDetailMode()
        {
            try
            {
                var monthlyInputs = new List<MonthlyInput>();
                
                for (int i = 0; i < 12; i++)
                {
                    var row = dgvMonthlyDetail.Rows[i];
                    monthlyInputs.Add(new MonthlyInput
                    {
                        Salary = ParseDecimal(row.Cells["Salary"].Value?.ToString() ?? "0"),
                        Bonus = ParseDecimal(row.Cells["Bonus"].Value?.ToString() ?? "0"),
                        Overtime = ParseDecimal(row.Cells["Overtime"].Value?.ToString() ?? "0"),
                        SocialSecurity = ParseDecimal(row.Cells["SocialSecurity"].Value?.ToString() ?? "0"),
                        HousingFund = ParseDecimal(row.Cells["HousingFund"].Value?.ToString() ?? "0"),
                        SpecialDeduction = ParseDecimal(row.Cells["SpecialDeduction"].Value?.ToString() ?? "0")
                    });
                }

                var yearlyResult = _detailCalculator.CalculateYearly(monthlyInputs);

                // 更新表格中的计算结果
                for (int i = 0; i < 12; i++)
                {
                    dgvMonthlyDetail.Rows[i].Cells["MonthlyTax"].Value = yearlyResult.MonthlyResults[i].MonthlyTax.ToString("N2");
                    dgvMonthlyDetail.Rows[i].Cells["TakeHome"].Value = yearlyResult.MonthlyResults[i].TakeHome.ToString("N2");
                }

                // 更新汇总显示
                lblDetailTotalIncome.Text = $"{yearlyResult.TotalIncome:N2} 元";
                lblDetailTotalDeduction.Text = $"{(yearlyResult.TotalIncome - yearlyResult.TotalTakeHome - yearlyResult.TotalTax):N2} 元";
                lblDetailTotalTax.Text = $"{yearlyResult.TotalTax:N2} 元";
                lblDetailTotalTakeHome.Text = $"{yearlyResult.TotalTakeHome:N2} 元";
                lblDetailEffectiveRate.Text = $"{yearlyResult.EffectiveRate:P2}";
            }
            catch
            {
                // 输入错误时不更新
            }
        }

        private void BtnCalculateSpecialDeduction_Click(object sender, EventArgs e)
        {
            // 打开专项附加扣除计算助手
            var specialDeductionForm = new SpecialDeductionForm();
            if (specialDeductionForm.ShowDialog() == DialogResult.OK)
            {
                // 将计算结果填入输入框
                txtSpecialDeduction.Text = specialDeductionForm.TotalDeduction.ToString("0");
            }
        }

        private void BtnApplyFirstMonth_Click(object sender, EventArgs e)
        {
            // 将1月的数据应用到2-12月
            if (dgvMonthlyDetail.Rows.Count < 12)
                return;

            var firstRow = dgvMonthlyDetail.Rows[0];
            string salary = firstRow.Cells["Salary"].Value?.ToString() ?? "0";
            string bonus = firstRow.Cells["Bonus"].Value?.ToString() ?? "0";
            string overtime = firstRow.Cells["Overtime"].Value?.ToString() ?? "0";
            string socialSecurity = firstRow.Cells["SocialSecurity"].Value?.ToString() ?? "0";
            string housingFund = firstRow.Cells["HousingFund"].Value?.ToString() ?? "0";
            string specialDeduction = firstRow.Cells["SpecialDeduction"].Value?.ToString() ?? "0";

            // 应用到2-12月
            for (int i = 1; i < 12; i++)
            {
                dgvMonthlyDetail.Rows[i].Cells["Salary"].Value = salary;
                dgvMonthlyDetail.Rows[i].Cells["Bonus"].Value = bonus;
                dgvMonthlyDetail.Rows[i].Cells["Overtime"].Value = overtime;
                dgvMonthlyDetail.Rows[i].Cells["SocialSecurity"].Value = socialSecurity;
                dgvMonthlyDetail.Rows[i].Cells["HousingFund"].Value = housingFund;
                dgvMonthlyDetail.Rows[i].Cells["SpecialDeduction"].Value = specialDeduction;
            }

            // 重新计算
            CalculateDetailMode();
            
            MessageBox.Show("已将1月数据应用到全年！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            // 确认重置
            var result = MessageBox.Show("确定要重置所有数据吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;

            // 重置所有行的数据
            for (int i = 0; i < 12; i++)
            {
                dgvMonthlyDetail.Rows[i].Cells["Salary"].Value = "0";
                dgvMonthlyDetail.Rows[i].Cells["Bonus"].Value = "0";
                dgvMonthlyDetail.Rows[i].Cells["Overtime"].Value = "0";
                dgvMonthlyDetail.Rows[i].Cells["SocialSecurity"].Value = "0";
                dgvMonthlyDetail.Rows[i].Cells["HousingFund"].Value = "0";
                dgvMonthlyDetail.Rows[i].Cells["SpecialDeduction"].Value = "0";
                dgvMonthlyDetail.Rows[i].Cells["MonthlyTax"].Value = "0.00";
                dgvMonthlyDetail.Rows[i].Cells["TakeHome"].Value = "0.00";
            }

            // 重新计算
            CalculateDetailMode();
        }
    }
}

