namespace ExerciciosClasseEstatica
{
    /// <summary>
    /// Classe estática para operações matemáticas básicas
    /// </summary>
    public static class Calculadora
    {
        /// <summary>
        /// Soma dois números
        /// </summary>
        public static double Somar(double a, double b)
        {
            return a + b;
        }

        /// <summary>
        /// Subtrai dois números
        /// </summary>
        public static double Subtrair(double a, double b)
        {
            return a - b;
        }

        /// <summary>
        /// Multiplica dois números
        /// </summary>
        public static double Multiplicar(double a, double b)
        {
            return a * b;
        }

        /// <summary>
        /// Divide dois números
        /// </summary>
        public static double Dividir(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Não é possível dividir por zero!");
            }
            return a / b;
        }

        /// <summary>
        /// Calcula a potência de um número
        /// </summary>
        public static double Potencia(double baseNum, double expoente)
        {
            return Math.Pow(baseNum, expoente);
        }

        /// <summary>
        /// Calcula a raiz quadrada de um número
        /// </summary>
        public static double RaizQuadrada(double numero)
        {
            if (numero < 0)
            {
                throw new ArgumentException("Não é possível calcular raiz quadrada de número negativo!");
            }
            return Math.Sqrt(numero);
        }
    }
}
