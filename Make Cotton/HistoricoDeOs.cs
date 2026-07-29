using System;
using System.Collections.Generic;
using System.Text;

namespace Make_Cotton
{
    internal static class HistoricoDeOs
    {
        public static void ArmazenarDados(Form1 form)
        {
            string numeroOS = form.OS.Text;
            int numeroEtiquetas = form.minhasetiquetas.Count;
            if (form.dadosArmazenados.ContainsKey(numeroOS))
            {
                int dadoAnterior = form.dadosArmazenados[numeroOS];
                MessageBox.Show($"[ATENÇÃO] A OS {numeroOS} JÁ FOI MODIFICADA: {form.dadosArmazenados[numeroOS]} VEZES.");
                dadoAnterior += numeroEtiquetas;
                form.dadosArmazenados.Remove(numeroOS);
                form.dadosArmazenados.Add(numeroOS, dadoAnterior);
            }
            else
            {
                form.dadosArmazenados.Add(numeroOS, numeroEtiquetas);
            }

        }
    }
}
