using System;
using System.Collections.Generic;
using System.Linq;

namespace BusParkLib
{

    public static class BusCalculator
    {

        public static double CalculateAverageMileage(List<double> mileages)
        {
            if (mileages == null || mileages.Count == 0)
                return 0;

            return Math.Round(mileages.Average(), 2);
        }

        public static double GetMaxMileage(List<double> mileages)
        {
            if (mileages == null || mileages.Count == 0)
                return 0;

            return mileages.Max();
        }

        public static double GetMinMileage(List<double> mileages)
        {
            if (mileages == null || mileages.Count == 0)
                return 0;

            return mileages.Min();
        }

        public static double CalculateTotalMileage(List<double> mileages)
        {
            if (mileages == null || mileages.Count == 0)
                return 0;

            return mileages.Sum();
        }

        public static double CalculateAverageAge(List<int> years)
        {
            if (years == null || years.Count == 0)
                return 0;

            int currentYear = DateTime.Now.Year;
            List<int> ages = years.Select(y => currentYear - y).ToList();
            return Math.Round(ages.Average(), 1);
        }
    }
}