using System;

namespace TK_PIT
{
    public class DepositCalculatorService
    {
        /// <summary>
        /// Расчёт простых процентов
        /// </summary>
        public double CalculateSimpleInterest(double principal, double annualRate, int months)
        {
            if (principal < 0 || annualRate < 0 || months <= 0)
                return 0;

            // Правильная формула: principal * rate * time_in_years
            return principal * (annualRate / 100.0) * (months / 12.0);
        }

        /// <summary>
        /// Расчёт сложных процентов (ежемесячная капитализация)
        /// </summary>
        public double CalculateCompoundInterest(double principal, double annualRate, int months)
        {
            if (principal < 0 || annualRate < 0 || months <= 0)
                return 0;

            double monthlyRate = annualRate / 100.0 / 12.0;
            double total = principal * Math.Pow(1 + monthlyRate, months);
            return total - principal;
        }
    }
}