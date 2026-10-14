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
                > 3.50 and < 3.71 => 0.85,
                > 3.70 and < 4.05 => 0.86,
                > 4.10 and < 4.40 => 0.87,
                > 4.40 and < 4.80 => 0.88,
                > 4.80 and < 5.00 => 0.89,
                > 5.00 and < 5.16 => 0.90,
                > 5.15 and < 5.50 => 0.91,
                _ => 0.87
            };
        }

        // MATH BEHIND SFI
        public static double sfiCalculate(double ui)
        {
            return ui switch
            {
                > 27.00 and < 27.70 => _random.NextDouble() * (10.5 - 10.0) + 10.0,
                > 27.70 and < 29.00 => _random.NextDouble() * (9.9 - 9.0) + 9.0,
                > 29.00 and < 30.00 => _random.NextDouble() * (8.9 - 8.0) + 8.0,
                > 30.00 and < 31.99 => _random.NextDouble() * (7.9 - 7.0) + 7.0,
                > 32.00 and < 32.59 => _random.NextDouble() * (6.9 - 6.7) + 6.7,
                > 32.59 and < 32.99 => _random.NextDouble() * (6.9 - 6.5) + 6.5,

                _ => 5.0
            };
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