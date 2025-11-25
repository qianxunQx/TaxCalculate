using System;
using System.Collections.Generic;
using System.Linq;

namespace TaxCalculator.Core
{
    /// <summary>
    /// 按月明细计算器（支持累计预扣预缴）
    /// </summary>
    public class MonthlyDetailCalculator
    {
        private readonly TaxConfig _config;

        public MonthlyDetailCalculator()
        {
            _config = TaxConfig.Instance;
        }

        /// <summary>
        /// 计算全年12个月的个税（累计预扣预缴法）
        /// </summary>
        public YearlyDetailResult CalculateYearly(List<MonthlyInput> monthlyInputs)
        {
            if (monthlyInputs == null || monthlyInputs.Count != 12)
                throw new ArgumentException("必须提供12个月的数据");

            var results = new List<MonthlyResult>();
            decimal cumulativeTaxableIncome = 0;
            decimal cumulativeTaxPaid = 0;

            for (int month = 1; month <= 12; month++)
            {
                var input = monthlyInputs[month - 1];
                
                // 当月收入
                decimal monthlyIncome = input.Salary + input.Bonus + input.Overtime;
                
                // 当月扣除
                decimal monthlyDeduction = input.SocialSecurity + input.HousingFund + input.SpecialDeduction;
                
                // 累计收入（1月到当前月）
                decimal monthlyStandardDeduction = _config.Settings.MonthlyStandardDeduction;
                cumulativeTaxableIncome += monthlyIncome - monthlyDeduction - monthlyStandardDeduction;
                cumulativeTaxableIncome = Math.Max(0, cumulativeTaxableIncome);
                
                // 根据累计应纳税所得额计算累计应纳税额
                decimal cumulativeTaxDue = CalculateTax(cumulativeTaxableIncome);
                
                // 当月应纳税额 = 累计应纳税额 - 累计已缴税额
                decimal currentMonthTax = Math.Max(0, cumulativeTaxDue - cumulativeTaxPaid);
                
                // 更新累计已缴税额
                cumulativeTaxPaid += currentMonthTax;
                
                // 当月到手金额 = 当月收入 - 社保 - 公积金 - 当月税额
                decimal takeHome = monthlyIncome - input.SocialSecurity - input.HousingFund - currentMonthTax;
                
                results.Add(new MonthlyResult
                {
                    Month = month,
                    MonthlyIncome = Math.Round(monthlyIncome, 2),
                    MonthlyDeduction = Math.Round(monthlyDeduction + monthlyStandardDeduction, 2),
                    MonthlyTax = Math.Round(currentMonthTax, 2),
                    TakeHome = Math.Round(takeHome, 2),
                    CumulativeIncome = Math.Round(results.Sum(r => r.MonthlyIncome) + monthlyIncome, 2),
                    CumulativeTax = Math.Round(cumulativeTaxPaid, 2),
                    CumulativeTakeHome = Math.Round(results.Sum(r => r.TakeHome) + takeHome, 2)
                });
            }

            return new YearlyDetailResult
            {
                MonthlyResults = results,
                TotalIncome = results.Sum(r => r.MonthlyIncome),
                TotalTax = results.Sum(r => r.MonthlyTax),
                TotalTakeHome = results.Sum(r => r.TakeHome),
                AverageMonthlyTakeHome = results.Average(r => r.TakeHome),
                EffectiveRate = results.Sum(r => r.MonthlyIncome) > 0 
                    ? results.Sum(r => r.MonthlyTax) / results.Sum(r => r.MonthlyIncome) 
                    : 0
            };
        }

        private decimal CalculateTax(decimal taxableIncome)
        {
            var brackets = _config.Settings.YearlyTaxBrackets; 
            foreach (var bracket in brackets)
            {
                if (taxableIncome >= bracket.Min && taxableIncome < bracket.Max)
                {
                    return taxableIncome * bracket.Rate - bracket.QuickDeduction;
                }
            }
            return 0;
        }
    }

    /// <summary>
    /// 单月输入数据
    /// </summary>
    public class MonthlyInput
    {
        public decimal Salary { get; set; }              // 工资
        public decimal Bonus { get; set; }               // 奖金
        public decimal Overtime { get; set; }            // 加班费
        public decimal SocialSecurity { get; set; }      // 社保
        public decimal HousingFund { get; set; }         // 公积金
        public decimal SpecialDeduction { get; set; }    // 专项附加扣除
    }

    /// <summary>
    /// 单月计算结果
    /// </summary>
    public class MonthlyResult
    {
        public int Month { get; set; }                   // 月份
        public decimal MonthlyIncome { get; set; }       // 当月收入
        public decimal MonthlyDeduction { get; set; }    // 当月扣除
        public decimal MonthlyTax { get; set; }          // 当月税额
        public decimal TakeHome { get; set; }            // 当月到手
        public decimal CumulativeIncome { get; set; }    // 累计收入
        public decimal CumulativeTax { get; set; }       // 累计税额
        public decimal CumulativeTakeHome { get; set; }  // 累计到手
    }

    /// <summary>
    /// 全年计算结果
    /// </summary>
    public class YearlyDetailResult
    {
        public List<MonthlyResult> MonthlyResults { get; set; } = new();
        public decimal TotalIncome { get; set; }         // 年度总收入
        public decimal TotalTax { get; set; }            // 年度总税额
        public decimal TotalTakeHome { get; set; }       // 年度总到手
        public decimal AverageMonthlyTakeHome { get; set; } // 月均到手
        public decimal EffectiveRate { get; set; }       // 实际税负
    }
}

