using System;
using System.Collections.Generic;
using System.Text;

namespace Make_Cotton
{
    public static class Warning
    {
        public static void duvidaAuto(object sender, EventArgs e)
        {
            MessageBox.Show("[Auto Inserir] << Opção de autoinserção de dados baseada no CLIPBOARD da MAQUINA.\n Certifique de Copiar corretamente as Etiquetas. \n[ATENÇÃO] SELECIONAR MANUAL APENAS APÓS FINALIZAR!");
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
    }
}
