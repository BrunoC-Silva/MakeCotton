using System;

namespace Make_Cotton
{
        internal static class MathHVI
    {
        private static readonly Random _random = Random.Shared;

        #region REGIAO DE CALCULOS PARA MÉTRICAS DO ALGODÃO

        // MATH BEHIND MAT
        public static double matCalculate(double mic)
        {
            return mic switch
            {
                > 3.70 and < 4.00 => 0.86,
                > 4.00 and < 4.30 => 0.87,
                > 4.30 and < 4.70 => 0.88,
                > 4.70 => 0.89,
                _ => 0.87
            };
        }

        // MATH BEHIND SFI
        public static double sfiCalculate(double ui)
        {
            return 50.5 - (0.5 * ui);
        }

        // MATH BEHIND LEAF (LEAF GRADE)
        public static double obterLeafGrade(double area)
        {
            return area switch
            {
                < 12 => 1,
                > 13 and < 20 => 2,
                > 21 and < 33 => 3,
                > 34 and < 50 => 4,
                > 51 and < 73 => 5,
                > 74 and < 105 => 6,
                > 105 => 7,
                _ => 0
            };
        }

        // MATH BEHIND CG (COLOR GRADE)
        public static double ObterColorGrade(double rd, double b)
        {
            return (rd, b) switch
            {
                // Série 11 to 71 (White)
                var (r, _b) when r >= 78.5 && _b >= 6.0 && _b <= 8.2 => 11,
                var (r, _b) when r >= 76.0 && r <= 78.4 && _b >= 6.0 && _b <= 8.7 => 21,
                var (r, _b) when r >= 73.0 && r <= 75.9 && _b >= 6.0 && _b <= 9.2 => 31,
                var (r, _b) when r >= 69.0 && r <= 72.9 && _b >= 6.0 && _b <= 9.7 => 41,
                var (r, _b) when r >= 64.0 && r <= 68.9 && _b >= 6.0 && _b <= 10.2 => 51,
                var (r, _b) when r >= 59.0 && r <= 63.9 && _b >= 6.0 && _b <= 10.7 => 61,
                var (r, _b) when r >= 53.0 && r <= 58.9 && _b >= 6.0 && _b <= 11.2 => 71,

                // Série 22 to 52 (Light Spotted)
                var (r, _b) when r >= 76.0 && r <= 78.4 && _b >= 8.8 && _b <= 10.5 => 22,
                var (r, _b) when r >= 73.0 && r <= 75.9 && _b >= 9.3 && _b <= 10.6 => 32,
                var (r, _b) when r >= 69.0 && r <= 72.9 && _b >= 9.8 && _b <= 10.8 => 42,
                var (r, _b) when r >= 64.0 && r <= 68.9 && _b >= 10.3 && _b <= 11.2 => 52,

                // Série 33 to 53 (Spotted)
                var (r, _b) when r >= 73.0 && r <= 75.9 && _b >= 10.7 && _b <= 12.8 => 33,
                var (r, _b) when r >= 69.0 && r <= 72.9 && _b >= 10.9 && _b <= 13.3 => 43,
                var (r, _b) when r >= 64.0 && r <= 68.9 && _b >= 11.3 && _b <= 13.8 => 53,

                _ => 31
            };
        }

        // Gera um número aleatório no intervalo
        public static double gerarMedia(double min, double max)
        {
            return _random.NextDouble() * (max - min) + min;
        }

        // Converte os textos e obtém o valor aleatório
        public static double obterMedia(string minText, string maxText)
        {
            double.TryParse(minText, out double min);
            double.TryParse(maxText, out double max);
            return gerarMedia(min, max);
        }

        #endregion
    }
}