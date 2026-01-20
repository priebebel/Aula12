namespace ExerciciosClasseEstatica
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== EXERCÍCIOS DE CLASSES ESTÁTICAS ===\n");

            // ===== EXERCÍCIO 1: CALCULADORA =====
            Console.WriteLine("1. CALCULADORA");
            Console.WriteLine("   Soma: 10 + 5 = " + Calculadora.Somar(10, 5));
            Console.WriteLine("   Subtração: 10 - 5 = " + Calculadora.Subtrair(10, 5));
            Console.WriteLine("   Multiplicação: 10 * 5 = " + Calculadora.Multiplicar(10, 5));
            Console.WriteLine("   Divisão: 10 / 5 = " + Calculadora.Dividir(10, 5));
            Console.WriteLine("   Potência: 2^3 = " + Calculadora.Potencia(2, 3));
            Console.WriteLine("   Raiz Quadrada: √16 = " + Calculadora.RaizQuadrada(16));

            // Exemplo de tratamento de erro
            try
            {
                Console.WriteLine("   Divisão por zero: 10 / 0 = " + Calculadora.Dividir(10, 0));
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine("   Erro: " + e.Message);
            }

            Console.WriteLine();

            // ===== EXERCÍCIO 2: CONVERSOR DE MOEDA =====
            Console.WriteLine("2. CONVERSOR DE MOEDA");
            double valorReal = 100.0;
            Console.WriteLine($"   R$ {valorReal:F2} em Dólar = $ {ConversorMoeda.RealParaDolar(valorReal):F2}");
            Console.WriteLine($"   R$ {valorReal:F2} em Euro = € {ConversorMoeda.RealParaEuro(valorReal):F2}");
            Console.WriteLine($"   R$ {valorReal:F2} em Libra = £ {ConversorMoeda.RealParaLibra(valorReal):F2}");

            double valorDolar = 50.0;
            Console.WriteLine($"   $ {valorDolar:F2} em Real = R$ {ConversorMoeda.DolarParaReal(valorDolar):F2}");

            Console.WriteLine();

            // ===== EXERCÍCIO 3: CONVERSOR DE TEMPERATURA =====
            Console.WriteLine("3. CONVERSOR DE TEMPERATURA");
            double celsius = 25.0;
            Console.WriteLine($"   {celsius}°C em Fahrenheit = {ConversorTemperatura.CelsiusParaFahrenheit(celsius):F2}°F");
            Console.WriteLine($"   {celsius}°C em Kelvin = {ConversorTemperatura.CelsiusParaKelvin(celsius):F2}K");

            double fahrenheit = 77.0;
            Console.WriteLine($"   {fahrenheit}°F em Celsius = {ConversorTemperatura.FahrenheitParaCelsius(fahrenheit):F2}°C");
            Console.WriteLine($"   {fahrenheit}°F em Kelvin = {ConversorTemperatura.FahrenheitParaKelvin(fahrenheit):F2}K");

            double kelvin = 298.15;
            Console.WriteLine($"   {kelvin}K em Celsius = {ConversorTemperatura.KelvinParaCelsius(kelvin):F2}°C");
            Console.WriteLine($"   {kelvin}K em Fahrenheit = {ConversorTemperatura.KelvinParaFahrenheit(kelvin):F2}°F");

            Console.WriteLine();

            // ===== CONCEITOS IMPORTANTES SOBRE CLASSES ESTÁTICAS =====
            Console.WriteLine("=== CONCEITOS DE CLASSES ESTÁTICAS ===");
            Console.WriteLine("1. Não podem ser instanciadas (não use 'new')");
            Console.WriteLine("2. Todos os membros devem ser estáticos");
            Console.WriteLine("3. Úteis para utilitários e funções auxiliares");
            Console.WriteLine("4. Compartilham estado entre todas as chamadas");
            Console.WriteLine("5. São carregadas uma única vez na memória");

            Console.WriteLine("\nPrograma finalizado!");
        }
    }
}
