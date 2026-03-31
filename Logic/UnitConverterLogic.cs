using System;

namespace DesktopAppAssignment.Logic
{
    public static class UnitConverterLogic
    {
        // Category options
        public const string CategoryTemperature = "Temperature";
        public const string CategoryLength = "Length";

        // Temperature units
        public const string TempCelsius = "Celsius";
        public const string TempFahrenheit = "Fahrenheit";
        public const string TempKelvin = "Kelvin";

        // Length units
        public const string LengthMeter = "Meter";
        public const string LengthKilometer = "Kilometer";
        public const string LengthMile = "Mile";
        public const string LengthFoot = "Foot";

        /// <summary>
        /// Converts a value between different temperature units.
        /// </summary>
        public static double ConvertTemperature(double value, string fromUnit, string toUnit)
        {
            if (fromUnit == toUnit) return value;

            // Convert everything to Celsius first
            double celsiusValue = value;
            if (fromUnit == TempFahrenheit)
            {
                celsiusValue = (value - 32) * 5.0 / 9.0;
            }
            else if (fromUnit == TempKelvin)
            {
                celsiusValue = value - 273.15;
            }

            // Convert from Celsius to the target unit
            if (toUnit == TempFahrenheit)
            {
                return (celsiusValue * 9.0 / 5.0) + 32;
            }
            else if (toUnit == TempKelvin)
            {
                return celsiusValue + 273.15;
            }

            return celsiusValue; // Target is Celsius
        }

        /// <summary>
        /// Converts a value between different length units.
        /// </summary>
        public static double ConvertLength(double value, string fromUnit, string toUnit)
        {
            if (fromUnit == toUnit) return value;

            // Convert everything to Meters first
            double meterValue = value;
            switch (fromUnit)
            {
                case LengthKilometer: meterValue = value * 1000.0; break;
                case LengthMile: meterValue = value * 1609.344; break;
                case LengthFoot: meterValue = value * 0.3048; break;
            }

            // Convert from Meters to the target unit
            switch (toUnit)
            {
                case LengthKilometer: return meterValue / 1000.0;
                case LengthMile: return meterValue / 1609.344;
                case LengthFoot: return meterValue / 0.3048;
            }

            return meterValue; // Target is Meters
        }
    }
}
