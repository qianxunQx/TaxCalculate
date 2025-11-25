using System;
using System.Drawing;
using System.Windows.Forms;
using TaxCalculator.Core;

namespace TaxCalculator
{
    public partial class SpecialDeductionForm : Form
    {
        private readonly TaxConfig _config = TaxConfig.Instance;
        public decimal TotalDeduction { get; private set; }

        public SpecialDeductionForm()
        {
            InitializeComponent();
            Calculate();
        }

        private void OnInputChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void Calculate()
        {
            decimal total = 0;

            // 1. 子女教育
            if (chkChildEducation.Checked)
            {
                int count = (int)numChildCount.Value;
                total += _config.Settings.SpecialDeductions.ChildEducation.MonthlyAmount * count;
            }

            // 2. 继续教育
            if (chkContinuingEducation.Checked)
            {
                if (rbDegree.Checked)
                    total += _config.Settings.SpecialDeductions.ContinuingEducation.DegreeMonthlyAmount;
                else if (rbVocational.Checked)
                    total += _config.Settings.SpecialDeductions.ContinuingEducation.VocationalYearlyAmount / 12;
            }

            // 3. 住房贷款利息
            if (chkHousingLoan.Checked)
            {
                total += _config.Settings.SpecialDeductions.HousingLoanInterest.MonthlyAmount;
            }

            // 4. 住房租金
            if (chkHousingRent.Checked)
            {
                if (rbMajorCity.Checked)
                    total += _config.Settings.SpecialDeductions.HousingRent.MajorCityAmount;
                else if (rbMediumCity.Checked)
                    total += _config.Settings.SpecialDeductions.HousingRent.MediumCityAmount;
                else if (rbSmallCity.Checked)
                    total += _config.Settings.SpecialDeductions.HousingRent.SmallCityAmount;
            }

            // 5. 赡养老人
            if (chkElderlySupport.Checked)
            {
                if (rbOnlyChild.Checked)
                    total += _config.Settings.SpecialDeductions.ElderlySupport.OnlyChildAmount;
                else if (rbSharedChild.Checked)
                {
                    decimal shareAmount = numShareAmount.Value;
                    total += Math.Min(shareAmount, _config.Settings.SpecialDeductions.ElderlySupport.SharedMaxAmount);
                }
            }

            // 6. 婴幼儿照护
            if (chkInfantCare.Checked)
            {
                int count = (int)numInfantCount.Value;
                total += _config.Settings.SpecialDeductions.InfantCare.MonthlyAmount * count;
            }

            TotalDeduction = total;
            lblTotal.Text = $"专项附加扣除合计：{total:N2} 元/月";
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

