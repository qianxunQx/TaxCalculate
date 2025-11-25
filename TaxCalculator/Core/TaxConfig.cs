using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TaxCalculator.Core
{
    /// <summary>
    /// 税务配置管理器
    /// </summary>
    public class TaxConfig
    {
        private static TaxConfig? _instance;
        private static readonly object _lock = new object();

        public TaxSettings Settings { get; private set; }

        private TaxConfig()
        {
            Settings = LoadConfig();
        }

        /// <summary>
        /// 获取配置单例
        /// </summary>
        public static TaxConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new TaxConfig();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// 从 JSON 文件加载配置
        /// </summary>
        private TaxSettings LoadConfig()
        {
            try
            {
                string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
                
                if (File.Exists(configPath))
                {
                    string json = File.ReadAllText(configPath);
                    var config = JsonSerializer.Deserialize<ConfigRoot>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    if (config?.TaxSettings != null)
                    {
                        return config.TaxSettings;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载配置文件失败: {ex.Message}，使用默认配置");
            }

            // 如果加载失败，返回默认配置
            return GetDefaultSettings();
        }

        /// <summary>
        /// 获取默认配置（备用）
        /// </summary>
        private TaxSettings GetDefaultSettings()
        {
            return new TaxSettings
            {
                Year = 2025,
                Description = "个人所得税配置文件（默认）",
                MonthlyStandardDeduction = 5000,
                YearlyStandardDeduction = 60000,
                MonthlyTaxBrackets = new List<TaxBracket>
                {
                    new() { Min = 0, Max = 5000, Rate = 0.00m, QuickDeduction = 0 },
                    new() { Min = 5000, Max = 8000, Rate = 0.03m, QuickDeduction = 0 },
                    new() { Min = 8000, Max = 17000, Rate = 0.10m, QuickDeduction = 210 },
                    new() { Min = 17000, Max = 30000, Rate = 0.20m, QuickDeduction = 1410 },
                    new() { Min = 30000, Max = 40000, Rate = 0.25m, QuickDeduction = 2660 },
                    new() { Min = 40000, Max = 60000, Rate = 0.30m, QuickDeduction = 4410 },
                    new() { Min = 60000, Max = 85000, Rate = 0.35m, QuickDeduction = 7160 },
                    new() { Min = 85000, Max = decimal.MaxValue, Rate = 0.45m, QuickDeduction = 15160 }
                },
                YearlyTaxBrackets = new List<TaxBracket>
                {
                    new() { Min = 0, Max = 36000, Rate = 0.03m, QuickDeduction = 0 },
                    new() { Min = 36000, Max = 144000, Rate = 0.10m, QuickDeduction = 2520 },
                    new() { Min = 144000, Max = 300000, Rate = 0.20m, QuickDeduction = 16920 },
                    new() { Min = 300000, Max = 420000, Rate = 0.25m, QuickDeduction = 31920 },
                    new() { Min = 420000, Max = 660000, Rate = 0.30m, QuickDeduction = 52920 },
                    new() { Min = 660000, Max = 960000, Rate = 0.35m, QuickDeduction = 85920 },
                    new() { Min = 960000, Max = decimal.MaxValue, Rate = 0.45m, QuickDeduction = 181920 }
                }
            };
        }

        /// <summary>
        /// 重新加载配置
        /// </summary>
        public void Reload()
        {
            Settings = LoadConfig();
        }
    }

    /// <summary>
    /// 配置文件根对象
    /// </summary>
    public class ConfigRoot
    {
        public TaxSettings TaxSettings { get; set; } = new();
    }

    /// <summary>
    /// 税务设置
    /// </summary>
    public class TaxSettings
    {
        public int Year { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal MonthlyStandardDeduction { get; set; }
        public decimal YearlyStandardDeduction { get; set; }
        public List<TaxBracket> MonthlyTaxBrackets { get; set; } = new();
        public List<TaxBracket> YearlyTaxBrackets { get; set; } = new();
        public SpecialDeductionsConfig SpecialDeductions { get; set; } = new();
    }

    /// <summary>
    /// 专项附加扣除配置
    /// </summary>
    public class SpecialDeductionsConfig
    {
        public ChildEducationConfig ChildEducation { get; set; } = new();
        public ContinuingEducationConfig ContinuingEducation { get; set; } = new();
        public MajorMedicalConfig MajorMedical { get; set; } = new();
        public HousingLoanInterestConfig HousingLoanInterest { get; set; } = new();
        public HousingRentConfig HousingRent { get; set; } = new();
        public ElderlySupportConfig ElderlySupport { get; set; } = new();
        public InfantCareConfig InfantCare { get; set; } = new();
    }

    public class ChildEducationConfig
    {
        public string Name { get; set; } = string.Empty;
        public decimal MonthlyAmount { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class ContinuingEducationConfig
    {
        public string Name { get; set; } = string.Empty;
        public decimal DegreeMonthlyAmount { get; set; }
        public decimal VocationalYearlyAmount { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class MajorMedicalConfig
    {
        public string Name { get; set; } = string.Empty;
        public decimal YearlyThreshold { get; set; }
        public decimal YearlyMaxAmount { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class HousingLoanInterestConfig
    {
        public string Name { get; set; } = string.Empty;
        public decimal MonthlyAmount { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class HousingRentConfig
    {
        public string Name { get; set; } = string.Empty;
        public decimal MajorCityAmount { get; set; }
        public decimal MediumCityAmount { get; set; }
        public decimal SmallCityAmount { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class ElderlySupportConfig
    {
        public string Name { get; set; } = string.Empty;
        public decimal OnlyChildAmount { get; set; }
        public decimal SharedMaxAmount { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class InfantCareConfig
    {
        public string Name { get; set; } = string.Empty;
        public decimal MonthlyAmount { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    /// <summary>
    /// 税率档次
    /// </summary>
    public class TaxBracket
    {
        public decimal Min { get; set; }
        public decimal Max { get; set; }
        public decimal Rate { get; set; }
        public decimal QuickDeduction { get; set; }
    }
}

