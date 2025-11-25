using System;
using System.Collections.Generic;

namespace TaxCalculator.Core
{
    /// <summary>
    /// 个税计算器核心引擎（统一使用累计预扣预缴法）
    /// </summary>
    public class TaxCalculator
    {
        private readonly TaxConfig _config;

        public TaxCalculator()
        {
            _config = TaxConfig.Instance;
        }

        /// <summary>
        /// 计算个人所得税（累计预扣预缴法）
        /// </summary>
        public TaxResult Calculate(TaxInput input)
        {
            // 计算税前总收入
            decimal totalIncome = input.Salary + input.Bonus;

            // 计算扣除合计
            decimal totalDeduction = input.SocialSecurity + input.HousingFund + 
                                    input.SpecialDeduction + input.StandardDeduction;

            // 计算应纳税所得额
            decimal taxableIncome = Math.Max(0, totalIncome - totalDeduction);

            // 统一使用年度税率表（累计预扣预缴法）
            // 月度计算时，将月度应纳税所得额视为累计应纳税所得额
            var brackets = _config.Settings.YearlyTaxBrackets;
            decimal tax = CalculateTax(taxableIncome, brackets);

            // 计算税后收入
            decimal afterTaxIncome = totalIncome - input.SocialSecurity - input.HousingFund - tax;

            // 计算实际税负
            decimal effectiveRate = totalIncome > 0 ? tax / totalIncome : 0;

            return new TaxResult
            {
                TotalIncome = Math.Round(totalIncome, 2),
                TotalDeduction = Math.Round(totalDeduction, 2),
                TaxableIncome = Math.Round(taxableIncome, 2),
                Tax = Math.Round(tax, 2),
                AfterTaxIncome = Math.Round(afterTaxIncome, 2),
                EffectiveRate = Math.Round(effectiveRate, 4)
            };
        }

        private decimal CalculateTax(decimal taxableIncome, List<TaxBracket> brackets)
        {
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
    /// 税务计算输入参数
    /// </summary>
    public class TaxInput
    {
        public decimal Salary { get; set; }              // 工资
        public decimal Bonus { get; set; }               // 奖金
        public decimal SocialSecurity { get; set; }      // 社保
        public decimal HousingFund { get; set; }         // 公积金
        public decimal SpecialDeduction { get; set; }    // 专项附加扣除
        public decimal StandardDeduction { get; set; }   // 基本减除费用
    }

    /// <summary>
    /// 税务计算结果
    /// </summary>
    public class TaxResult
    {
        public decimal TotalIncome { get; set; }         // 税前总收入
        public decimal TotalDeduction { get; set; }      // 扣除合计
        public decimal TaxableIncome { get; set; }       // 应纳税所得额
        public decimal Tax { get; set; }                 // 应纳税额
        public decimal AfterTaxIncome { get; set; }      // 税后收入
        public decimal EffectiveRate { get; set; }       // 实际税负
    }
}

