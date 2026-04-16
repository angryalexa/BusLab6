using System;
using System.Text.RegularExpressions;

namespace BusParkLib
{

    public static class BusValidator
    {
     
        private const string PLATE_PATTERN = "^[АВЕКМНОРСТУХ]\\d{3}[АВЕКМНОРСТУХ]{2}$";
        private const int MIN_YEAR = 1990;
        private const int MIN_CAPACITY = 20;
        private const int MAX_CAPACITY = 150;
        private const double MAX_REASONABLE_MILEAGE = 2000000;

        public static bool IsValidPlateNumber(string plate)
        {
            if (string.IsNullOrWhiteSpace(plate))
                return false;

            return Regex.IsMatch(plate.ToUpper(), PLATE_PATTERN);
        }


        public static bool IsValidYear(int year)
        {
            return year >= MIN_YEAR && year <= DateTime.Now.Year;
        }


        public static bool IsValidCapacity(int capacity)
        {
            return capacity >= MIN_CAPACITY && capacity <= MAX_CAPACITY;
        }


        public static bool IsValidMileage(double mileage)
        {
            return mileage >= 0 && mileage <= MAX_REASONABLE_MILEAGE;
        }


        public static bool IsNotEmpty(string input)
        {
            return !string.IsNullOrWhiteSpace(input);
        }
    }
}