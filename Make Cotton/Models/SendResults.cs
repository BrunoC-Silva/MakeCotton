using ReaLTaiizor.Controls;
using System;
using System.Collections.Generic;
using System.IO;

namespace Make_Cotton
{

    internal class SendResults
    {
        Random random = new Random();
        public void btnGerarArquivo_Click(Form1 form)
        {
            List<string> resultadosPremier = new List<string>();
            List<string> resultadosUster = new List<string>();
            string resultLine = "";

            //generates the median of min and max, create a new variable with the result.
            for (int i = 0; i < form.minhasetiquetas.Count; i++)
            {
                #region REGIAO DE FORMATAÇÃO E OBTENÇÃO DE MÉDIA DOS PARAMETROS
                //Generic forms
                double uhml = MathHVI.obterMedia(form.uhmlMin.Text, form.uhmlMax.Text);
                double ui = MathHVI.obterMedia(form.uiMin.Text, form.uiMax.Text);
                double str = MathHVI.obterMedia(form.strMin.Text, form.strMax.Text);
                double mic = MathHVI.obterMedia(form.micMin.Text, form.micMax.Text);
                double rd = MathHVI.obterMedia(form.rdMin.Text, form.rdMax.Text);
                double b = MathHVI.obterMedia(form.bMin.Text, form.bMax.Text);
                double area = MathHVI.obterMedia(form.areaMin.Text, form.areaMax.Text);

                //Specific forms
                double ml = MathHVI.gerarMedia(28.0, 30.0);
                double elg = MathHVI.gerarMedia(6.3, 6.7);
                double count = MathHVI.gerarMedia(10, 40);
                // ATENÇÃO: 'mr' não é usado no arquivo, mas consome um valor de Random.Shared.
                // Removê-lo mudaria a sequência aleatória das etiquetas seguintes — deixar como está.
                double mr = MathHVI.gerarMedia(20, 80);
                double cg = MathHVI.ObterColorGrade(rd, b);
                double sfi = MathHVI.sfiCalculate(uhml);
                double mat = MathHVI.matCalculate(mic);
                double leftgrade = MathHVI.obterLeafGrade(area);

                //formated strings
                string cguster = $"{cg}-{random.Next(1, 2)}";
                string cgres = $""" "{cg}-{random.Next(1, 2)}" """;
                string leafgradeRes = $""" "{leftgrade}" """;
                #endregion

                //--------------PREMIER RESULT---------------------------------------------------------------

                #region CRIAÇÃO DO DOCUMENTO PARA ENVIAR A PARA PREMIER
                var fardo = "";
                var fardouster = "";
                //format the label number and excludes point caracter
                try
                {
                    fardo = $"""" "{(form.minhasetiquetas[i].Text).Replace(".", "")}" """";
                    fardouster = form.minhasetiquetas[i].Text.Replace(".", "");
                }
                catch
                {
                    MessageBox.Show("Formato incorreto de etiqueta");
                }
                //save label results on a string
                string resultado = $"{i + 1}\t{fardo}\t{ml.ToString("F")}\t{uhml.ToString("F")}\t{ui.ToString("F1")}" +
                                   $"\t{elg.ToString("F1")}\t{str.ToString("F1")}\t{mic.ToString("F")}" +
                                   $"\t{rd.ToString("F1")}\t{b.ToString("F1")}\t{cgres}" +
                                   $"\t{sfi.ToString("F1")}\t{leafgradeRes}\t{count.ToString("####")}\t0.{area.ToString("####")}\t{mat.ToString("F1")}";
                //add result string to a list<string>
                resultadosPremier.Add(resultado);



                #endregion


                //---------------USTER RESULT---------------------------------------------------------------

                #region CRIAÇÃO DO DOCUMENTO PARA ENVIAR PARA A USTER

                string datee = form.DATA.Text;
                string os = form.OS.Text;
                int minutes = 0;

                //Generate a median minutes 
                string hour = form.hourBox.Text;
                try
                {
                    minutes = int.Parse(hour.Substring(3));
                }
                catch (Exception)
                {
                    MessageBox.Show($"Insira um horário válido! (etiqueta {i + 1} de {form.minhasetiquetas.Count})");
                    return; // aborta tudo: um "break" aqui deixava resultadosPremier/resultadosUster
                            // com menos itens que form.minhasetiquetas.Count, gerando arquivo incompleto sem aviso
                }
                int genMinutes = random.Next((minutes / 2), minutes);
                hour = $"{hour.Substring(0, 2)}:{genMinutes}";
                //--------------------------------------------------

                //Format date
                string toShowFormatDate;
                try
                {
                    string newDate = datee.Replace("/", "");
                    string day = newDate.Substring(0, 2);
                    string mounth = newDate.Substring(2);
                    toShowFormatDate = TextFormat.FormatDate(day, mounth);
                }
                catch (Exception)
                {
                    MessageBox.Show($"Insira uma data válida! (etiqueta {i + 1} de {form.minhasetiquetas.Count})");
                    return; // mesmo motivo: evita continuar com listas de tamanhos diferentes
                }
                //--------------------------------------------------

                string resultUster = $"HVI1000@@05@Line{form.maquinaSelecionada}\t@{toShowFormatDate}@{hour}@{i + 1}@" + Environment.NewLine +
                                        $"HVI1000@L&S@02@Line{form.maquinaSelecionada}\t\t@{toShowFormatDate}@{hour}@{os}#0{i + 1}\t@{fardouster}\t" +
                                        $"@{uhml.ToString("F")}@n@n@{ui.ToString("F1")}@n@n@{str.ToString("F1")}@n@n@ {elg.ToString("F1")}@ {sfi.ToString("F1")}@\t@ 23.6@ 44.0@18@" + Environment.NewLine +
                                        $"HVI1000@MIC@02@Line{form.maquinaSelecionada}\t\t@{toShowFormatDate}@{hour}@{os}#0{i + 1}\t@{fardouster}\t@{mic.ToString("F")}@n@43@" + Environment.NewLine +
                                        $"HVI1000@SCI@02@Line{form.maquinaSelecionada}\t\t@{toShowFormatDate}@{hour}@{os}#0{i + 1}\t@{fardouster}\t@0123@n@0000@@41@" + Environment.NewLine +
                                        $"HVI1000@C&T@02@Line{form.maquinaSelecionada}\t\t@{toShowFormatDate}@{hour}@{os}#0{i + 1}\t@{fardouster}\t@n@{rd.ToString("F1")}@n@ {b.ToString("F1")}@n@{cguster}@n@n@ {count.ToString("####")}@0.{area.ToString("####")}@n@6@n@27@" + Environment.NewLine +
                                        $"HVI1000@MAT@02@Line{form.maquinaSelecionada}\t\t@{toShowFormatDate}@{hour}@{os}#0{i + 1}\t@{fardouster}\t@{mat.ToString("F")}@n@@@@112@" + Environment.NewLine +
                                        $"HVI1000@@06@Line{form.maquinaSelecionada}\t@{toShowFormatDate}@{hour}@{i + 2}@" + Environment.NewLine; // <-- IMPORTANTE: Quebra de linha no final do arquivo!;

                resultadosUster.Add(resultUster);
                #endregion
            }

            //------------------PREMIER SAVE ARCHIVE---------------------------------------------------------

            #region SALVAR O DOCUMENTO MANUALMENTE DA PREMIER
            if (form.selectmaq.Text == "[Manual] Premier")
            {
                foreach (string v in resultadosPremier)
                {
                    resultLine += $"{v}\n";
                }

                //save all data to txt archive in premier format on our machine
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.Filter = "Arquivos de Texto (*.txt)|*.txt|Todos os arquivos (*.*)|*.*";
                    dialog.FilterIndex = 1;
                    dialog.FileName = $"{form.OS.Text}.txt";


                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        string caminho = dialog.FileName;

                        File.WriteAllText(caminho, resultLine);

                        MessageBox.Show($"[PREMIER] | Arquivo Salvo!");
                    }
                }
            }

            #endregion
            //------------------END PREMIER------------------------------------------------------------------


            //------------------USTER SAVE ARCHIVE-----------------------------------------------------------

            #region SALVAR MANUALMENTE E AUTOMATICAMENTE DOCUMENTO DA USTER
            //Save MANUAL USTER
            if (form.selectmaq.Text == "[Manual] Uster")
            {
                if (resultadosUster == null || resultadosUster.Count == 0)
                {
                    MessageBox.Show("Não há resultados do Uster para salvar!");
                    return;
                }

                for (int i = 0; i < resultadosUster.Count; i++)
                {
                    if (i == 0)
                    {
                        MessageBox.Show("[Manual] Exportando Uster...");
                    }

                    using (SaveFileDialog dialog = new SaveFileDialog())
                    {
                        dialog.Filter = "Arquivos de Texto (*.txt)|*.txt|Todos os arquivos (*.*)|*.*";
                        dialog.FilterIndex = 1;
                        if (form.cleanContext == true)
                        {
                            dialog.FileName = $"U1_{form.OS.Text}_REP{i + 1}.h1";
                        }
                        else
                        {
                            dialog.FileName = $"U1_{form.OS.Text}_REP{form.enumeradorDeArquivosSalvos + 1}.h1";
                        }

                        if (dialog.ShowDialog() == DialogResult.OK)
                        {
                            string caminho = dialog.FileName;

                            File.WriteAllText(caminho, resultadosUster[i], new System.Text.UTF8Encoding(false));

                            MessageBox.Show($"[USTER] | Arquivo Salvo!");
                        }
                        else
                        {
                            MessageBox.Show("Salvamento Cancelado!");
                            break;
                        }
                    }
                }
            }

            if (form.maquinaSelecionada >= 1 && form.selectmaq.Text != "[Manual] Uster" && form.selectmaq.Text != "[Manual] Premier")
            {
                for (int i = 0; i < resultadosUster.Count; i++)
                {
                    //Save na Pasta
                    try
                    {
                        string caminhoAutomatico = @$"\\192.168.1.100\zenlogic\Uster\U1_";
                        //string caminhoAutomatico = @$"C:\Users\Loss\Documents\uster\U1_";

                        if (form.cleanContext == true)
                        {
                            caminhoAutomatico += $"{form.OS.Text}_REP{i + 1}.h1";
                        }
                        else
                        {
                            caminhoAutomatico += $"{form.OS.Text}_REP{form.enumeradorDeArquivosSalvos + 1}.h1";
                        }
                        File.WriteAllText(caminhoAutomatico, resultadosUster[i]);
                    }
                    catch
                    {
                        if (i == 0)
                        {
                            MessageBox.Show("Caminho Inválido! Selecione manualmente o destino.");
                        }
                        using (SaveFileDialog dialog = new SaveFileDialog())
                        {
                            dialog.Filter = "Arquivos de Texto (*.txt)|*.txt|Todos os arquivos (*.*)|*.*";
                            dialog.FilterIndex = 1;
                            if (form.cleanContext == true)
                            {
                                dialog.FileName = $"U1_{form.OS.Text}_REP{i + 1}.h1";
                            }
                            else
                            {
                                dialog.FileName = $"U1_{form.OS.Text}_REP{form.enumeradorDeArquivosSalvos + 1}.h1";
                            }

                            if (dialog.ShowDialog() == DialogResult.OK)
                            {
                                string caminho = dialog.FileName;

                                File.WriteAllText(caminho, resultadosUster[i], new System.Text.UTF8Encoding(false));

                                MessageBox.Show($"[USTER] | Arquivo Salvo!");
                            }
                        }
                    }
                }

            }
            #endregion

            //-----------------END USTER---------------------------------------------------------------------

            try
            {
                // Fire-and-forget consciente: a rotina de exclusão é longa e não
                // precisamos travar o fluxo de geração de arquivo esperando por ela.
                _ = form.DeletFilesButton(this, EventArgs.Empty);

            }
            catch 
            {
                MessageBox.Show("Não foi possivel excluir os arquivos da pasta LOGS!");
            }

            if (form.cleanContext == true)
            {
                form.Clean_Finish();
                form.fardosText.Text = $"Fardos analisados {form.fardosAnalisados}";
                form.textoEtiquetasNaoGeradas.Visible = true;
                LockAndUnlockMethods.LockAll(form);
            }
            else
            {
                form.fardosText.Text = $"Fardos analisados {form.fardosAnalisados}";

                form.contadorDeEtiquetas.Text = "0";
                form.minhasetiquetas.Clear();

                for (int i = form.pnlEtiquetas.Controls.Count - 1; i >= 0; i--)
                {
                    if (form.pnlEtiquetas.Controls[i] is DungeonTextBox textbox)
                    {
                        textbox.Dispose();
                    }
                }

                form.HistoricoCopias.Clear();
                form.quantidadeDeEtiquetas = 0;
            }

        }

    }
}