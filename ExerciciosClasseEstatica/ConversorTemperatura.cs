namespace ExerciciosClasseEstatica
{
    /// <summary>
    /// Classe estática para conversão de temperaturas
    /// </summary>
    public static class ConversorTemperatura
    {
        /// <summary>
        /// Converte de Celsius para Fahrenheit
        /// </summary>
        public static double CelsiusParaFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        /// <summary>
        /// Converte de Fahrenheit para Celsius
        /// </summary>
        public static double FahrenheitParaCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        /// <summary>
        /// Converte de Celsius para Kelvin
        /// </summary>
        public static double CelsiusParaKelvin(double celsius)
        {
            return celsius + 273.15;
        }

        /// <summary>
        /// Converte de Kelvin para Celsius
        /// </summary>
        public static double KelvinParaCelsius(double kelvin)
        {
            return kelvin - 273.15;
        }

        /// <summary>
        /// Converte de Fahrenheit para Kelvin
        /// </summary>
        public static double FahrenheitParaKelvin(double fahrenheit)
        {
            double celsius = FahrenheitParaCelsius(fahrenheit);
            return CelsiusParaKelvin(celsius);
        }

        /// <summary>
        /// Converte de Kelvin para Fahrenheit
        /// </summary>
        public static double KelvinParaFahrenheit(double kelvin)
        {
            double celsius = KelvinParaCelsius(kelvin);
            return CelsiusParaFahrenheit(celsius);
        }
    }
}
