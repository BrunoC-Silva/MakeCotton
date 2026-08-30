using System;
using System.Collections.Generic;
using System.Text;

namespace Make_Cotton
{
    public static class Warning
    {

        public static void Error1000()
        {
            MessageBox.Show(
                "[ERROR 1002] OS já ANALISADA!",
                "Atenção - Make Cotton",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
        public static void Error1001()
        {
            MessageBox.Show(
                "[ERROR 1002] O Valor da OS não pode ser menor que [6] ou NULO!",
                "Atenção - Make Cotton",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
        public static void Error1002()
        {
            MessageBox.Show(
                "[ERROR 1002] O Valor da etiqueta não pode ser NULO!",
                "Atenção - Make Cotton",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        public static void Error1003()
        {
            MessageBox.Show(
                "[ERROR 1003] Etiqueta duplicada IDENTIFICADA!",
                "Atenção - Make Cotton",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        public static void Error1005()
        {
            MessageBox.Show(
               "[ERROR 1005] DATA INVÁLIDA!",
               "Atenção - Make Cotton",
               MessageBoxButtons.OK,
               MessageBoxIcon.Warning
            );
        }

        public static void Error1006()
        {
            MessageBox.Show(
               "[ERROR 1006] INSIRA UM NÚMERO DE REPETIÇÕES VÁLIDO!",
               "Atenção - Make Cotton",
               MessageBoxButtons.OK,
               MessageBoxIcon.Warning
            );
        }
    }
}
