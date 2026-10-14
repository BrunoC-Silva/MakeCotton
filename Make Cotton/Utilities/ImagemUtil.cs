using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace Make_Cotton
{
    /// <summary>
    /// Cuida de ler/otimizar as imagens anexadas antes de irem para o banco.
    /// Imagens muito grandes são reduzidas e recomprimidas para o banco (Neon)
    /// não inchar. Imagens pequenas são mantidas como estão (sem perda).
    /// </summary>
    internal static class ImagemUtil
    {
        private const long TamanhoLimiteOriginal = 1_800_000; // ~1,8 MB
        private const int LadoMaximoOriginal = 2200;
        private const int LadoMaximoReduzido = 1920;
        private const long QualidadeJpeg = 82L;

        /// <summary>Extensões aceitas no diálogo de anexo.</summary>
        public static readonly string FiltroArquivos =
            "Imagens (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Todos os arquivos (*.*)|*.*";

        /// <summary>
        /// Lê o arquivo e devolve os bytes já prontos para gravar, com o content-type.
        /// Se a imagem for pequena, devolve o arquivo original sem recompressão.
        /// </summary>
        public static (byte[] dados, string contentType) Preparar(string caminho)
        {
            byte[] original = File.ReadAllBytes(caminho);
            string ext = Path.GetExtension(caminho).ToLowerInvariant();
            string contentType = ContentTypeDe(ext);

            Image? imagem = null;
            try
            {
                using var ms = new MemoryStream(original);
                imagem = Image.FromStream(ms, useEmbeddedColorManagement: false, validateImageData: false);

                if (original.LongLength <= TamanhoLimiteOriginal
                    && imagem.Width <= LadoMaximoOriginal
                    && imagem.Height <= LadoMaximoOriginal)
                {
                    return (original, contentType);
                }

                double escala = Math.Min(
                    (double)LadoMaximoReduzido / imagem.Width,
                    (double)LadoMaximoReduzido / imagem.Height);
                if (escala > 1) escala = 1;
                int largura = Math.Max(1, (int)Math.Round(imagem.Width * escala));
                int altura = Math.Max(1, (int)Math.Round(imagem.Height * escala));

                using var destino = new Bitmap(largura, altura);
                using (var g = Graphics.FromImage(destino))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.CompositingQuality = CompositingQuality.HighQuality;
                    g.Clear(Color.White); // achata transparência em branco (JPEG não tem alfa)
                    g.DrawImage(imagem, 0, 0, largura, altura);
                }

                using var saida = new MemoryStream();
                var codificador = ObterCodificadorJpeg();
                if (codificador != null)
                {
                    var parametros = new EncoderParameters(1);
                    parametros.Param[0] = new EncoderParameter(Encoder.Quality, QualidadeJpeg);
                    destino.Save(saida, codificador, parametros);
                }
                else
                {
                    destino.Save(saida, ImageFormat.Jpeg);
                }

                return (saida.ToArray(), "image/jpeg");
            }
            finally
            {
                imagem?.Dispose();
            }
        }

        /// <summary>Gera uma miniatura a partir dos bytes guardados no banco.</summary>
        public static Image CriarMiniatura(byte[] dados, int ladoMaximo)
        {
            using var ms = new MemoryStream(dados);
            using var origem = Image.FromStream(ms);
            double escala = Math.Min((double)ladoMaximo / origem.Width, (double)ladoMaximo / origem.Height);
            if (escala > 1) escala = 1;
            int largura = Math.Max(1, (int)Math.Round(origem.Width * escala));
            int altura = Math.Max(1, (int)Math.Round(origem.Height * escala));

            var miniatura = new Bitmap(largura, altura);
            using var g = Graphics.FromImage(miniatura);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(origem, 0, 0, largura, altura);
            return miniatura;
        }

        private static string ContentTypeDe(string ext) => ext switch
        {
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".bmp" => "image/bmp",
            _ => "image/jpeg",
        };

        private static ImageCodecInfo? ObterCodificadorJpeg()
        {
            foreach (var codec in ImageCodecInfo.GetImageEncoders())
                if (codec.FormatID == ImageFormat.Jpeg.Guid)
                    return codec;
            return null;
        }
    }
}
