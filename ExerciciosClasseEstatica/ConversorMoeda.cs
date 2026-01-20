namespace ExerciciosClasseEstatica
{
    /// <summary>
    /// Classe estática para conversão de moedas
    /// </summary>
    public static class ConversorMoeda
    {
        // Taxas de câmbio (valores exemplo)
        private static double cotacaoDolar = 5.20;
        private static double cotacaoEuro = 6.15;
        private static double cotacaoLibra = 7.05;

        /// <summary>
        /// Converte de Real para Dólar
        /// </summary>
        public static double RealParaDolar(double valorEmReal)
        {
            return valorEmReal / cotacaoDolar;
        }

        /// <summary>
        /// Converte de Dólar para Real
        /// </summary>
        public static double DolarParaReal(double valorEmDolar)
        {
            return valorEmDolar * cotacaoDolar;
        }

        /// <summary>
        /// Converte de Real para Euro
        /// </summary>
        public static double RealParaEuro(double valorEmReal)
        {
            return valorEmReal / cotacaoEuro;
        }

        /// <summary>
        /// Converte de Euro para Real
        /// </summary>
        public static double EuroParaReal(double valorEmEuro)
        {
            return valorEmEuro * cotacaoEuro;
        }

        /// <summary>
        /// Converte de Real para Libra
        /// </summary>
        public static double RealParaLibra(double valorEmReal)
        {
            return valorEmReal / cotacaoLibra;
        }

        /// <summary>
        /// Converte de Libra para Real
        /// </summary>
        public static double LibraParaReal(double valorEmLibra)
        {
            return valorEmLibra * cotacaoLibra;
        }

        /// <summary>
        /// Atualiza a cotação do Dólar
        /// </summary>
        public static void AtualizarCotacaoDolar(double novaCotacao)
        {
            cotacaoDolar = novaCotacao;
        }

        /// <summary>
        /// Atualiza a cotação do Euro
        /// </summary>
        public static void AtualizarCotacaoEuro(double novaCotacao)
        {
            cotacaoEuro = novaCotacao;
        }

        /// <summary>
        /// Atualiza a cotação da Libra
        /// </summary>
        public static void AtualizarCotacaoLibra(double novaCotacao)
        {
            cotacaoLibra = novaCotacao;
        }
    }
}
