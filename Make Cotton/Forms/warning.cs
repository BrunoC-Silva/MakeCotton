using System;
using System.Collections.Generic;
using System.Text;

namespace Make_Cotton
{
    public static class Warning
    {

        public static void Error1001()
        {
            MessageBox.Show(
                "[ERROR 1001] O Valor da OS não pode ser menor que [6] ou NULO!",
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
        public static void ShortCuts()
        {
            MessageBox.Show(
               "[ATALHOS] \n E = HABILITAR ELG \n A = HABILITAR AREA \n C = HABILITAR COUNT \n M = HABILITAR MAT \n S = HABILITAR SFI \n ESC = CANCELAR CAPTURA",
               "Atenção - Make Cotton",
               MessageBoxButtons.OK,
               MessageBoxIcon.Warning
            );
        }
        public static void Warning1()
        {
            MessageBox.Show(
                "[ROT_1001] Rotina de exclusão de logs CONCLUIDA!",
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
