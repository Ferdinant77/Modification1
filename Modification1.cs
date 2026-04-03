using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modification1
{
    public class SalaryCalculator
    {
        // Рассчитывает базовую зарплату до вычета налогов
        public double CalculateBaseSalary(double hours, double rate)
        {
            return hours * rate; // часы * ставка
        }

        // Рассчитывает чистую зарплату после вычета налогов
        public double CalculateNetSalary(double hours, double rate)
        {
            double gross = CalculateBaseSalary(hours, rate); // получаем gross зарплату
            return gross; // TODO: добавить вычет налогов
        }
    }

    public class ModifiedSalaryCalculator : SalaryCalculator
    {
        // Новый метод, скрывающий родительский
        // Расчет чистой зарплаты с бонусом и налогом
        public new double CalculateNetSalary(double hours, double rate, double bonus = 0)
        {
            double gross = CalculateBaseSalary(hours, rate); // базовая зарплата
            gross += bonus; // добавляем бонус

            double tax = 0; // инициализация налога
            if (gross <= 25000) // если доход до 25000
                tax = gross * 0.10; // налог 10%


            return gross - tax; // возвращаем зарплату за вычетом налога
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            SalaryCalculator oldCalc = new SalaryCalculator(); // старый калькулятор
            double oldNet = oldCalc.CalculateNetSalary(160, 250); // 160ч * 250 = 40000
            Console.WriteLine($"Старая версия: {oldNet}"); // вывод старого результата

            ModifiedSalaryCalculator newCalc = new ModifiedSalaryCalculator(); // новый калькулятор
            double newNet = newCalc.CalculateNetSalary(160, 250, 3000); // с бонусом 3000
            Console.WriteLine($"Новая версия: {newNet}"); // вывод с бонусом

            double noBonus = newCalc.CalculateNetSalary(160, 250); // без бонуса (bonus = 0 по умолчанию)
            Console.WriteLine($"Без премий: {noBonus}"); // вывод без бонуса

        }
    }
    
}
