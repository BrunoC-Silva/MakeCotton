using System.Security.Cryptography.X509Certificates;

namespace Make_Cotton
{
    partial class Form1
    {
        private SendResults resultsSend = new SendResults();

        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ReaLTaiizor.Controls.GroupBox TopMenu;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            MakeCottonName = new Label();
            menuLateralButton = new ReaLTaiizor.Controls.Button();
            pictureBox3 = new PictureBox();
            nomeUsuario = new Label();
            roleUsuario = new Label();
            panel8 = new Panel();
            foreverMinimize1 = new ReaLTaiizor.Controls.ForeverMinimize();
            foreverMaximize1 = new ReaLTaiizor.Controls.ForeverMaximize();
            foreverClose2 = new ReaLTaiizor.Controls.ForeverClose();
            versaoForm = new Label();
            menuLateral = new ReaLTaiizor.Controls.GroupBox();
            panel4 = new Panel();
            exibirFardosAnalisados = new CheckBox();
            label3 = new Label();
            selecionarVelocidadedeParametro = new ReaLTaiizor.Controls.AloneComboBox();
            exibirNotificacoes = new CheckBox();
            restartApplicationButton = new ReaLTaiizor.Controls.Button();
            relatorios = new ReaLTaiizor.Controls.Button();
            automaticselectedmode = new ReaLTaiizor.Controls.GroupBox();
            porEtiq = new ReaLTaiizor.Controls.Button();
            porParam = new ReaLTaiizor.Controls.Button();
            analiseMode = new ReaLTaiizor.Controls.GroupBox();
            selecAutomatica = new ReaLTaiizor.Controls.Button();
            selecManual = new ReaLTaiizor.Controls.Button();
            label14 = new Label();
            fardosText = new ReaLTaiizor.Controls.Button();
            label56 = new Label();
            pictureBox4 = new PictureBox();
            pictureBox2 = new PictureBox();
            label37 = new Label();
            btnGerarArquivo = new ReaLTaiizor.Controls.AirButton();
            ss = new ReaLTaiizor.Controls.GroupBox();
            metriLabel = new GroupBox();
            barra_horizontal2 = new Panel();
            barra_horizontal3 = new Panel();
            barra_horizontal4 = new Panel();
            barra_horizontal5 = new Panel();
            barra_horizontal6 = new Panel();
            barra_horizontal7 = new Panel();
            label13 = new Label();
            areaDefinidatext = new Label();
            bDefinidatext = new Label();
            areaDuplicate = new Label();
            RD = new Label();
            areaMin = new TextBox();
            label29 = new Label();
            areaMax = new TextBox();
            bDuplicate = new Label();
            label21 = new Label();
            bMin = new TextBox();
            rdDefinidatext = new Label();
            bMax = new TextBox();
            strDefinidatext = new Label();
            rdDuplicate = new Label();
            UNF = new Label();
            rdMin = new TextBox();
            rdMax = new TextBox();
            strDuplicate = new Label();
            unfDefinidatext = new Label();
            strMin = new TextBox();
            label9 = new Label();
            strMax = new TextBox();
            unfDuplicate = new Label();
            label7 = new Label();
            uiMin = new TextBox();
            lenDefinidatext = new Label();
            uiMax = new TextBox();
            micDefinidatext = new Label();
            lenDuplicate = new Label();
            uhmlMin = new TextBox();
            micDuplicate = new Label();
            uhmlMax = new TextBox();
            label10 = new Label();
            micMin = new TextBox();
            label8 = new Label();
            micMax = new TextBox();
            label5 = new Label();
            label4 = new Label();
            gestaoDados = new ReaLTaiizor.Controls.GroupBox();
            label11 = new Label();
            label15 = new Label();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            label31 = new Label();
            export = new PictureBox();
            label32 = new Label();
            label19 = new Label();
            button1 = new PictureBox();
            label20 = new Label();
            label17 = new Label();
            importarDados = new PictureBox();
            button4 = new ReaLTaiizor.Controls.Button();
            label16 = new Label();
            button3 = new ReaLTaiizor.Controls.Button();
            button2 = new ReaLTaiizor.Controls.Button();
            label18 = new Label();
            button5 = new ReaLTaiizor.Controls.Button();
            dadosFechamento = new ReaLTaiizor.Controls.GroupBox();
            saveauto = new ReaLTaiizor.Controls.CheckBox();
            panel2 = new Panel();
            hourBox = new ReaLTaiizor.Controls.DungeonTextBox();
            label46 = new Label();
            DATA = new ReaLTaiizor.Controls.DungeonTextBox();
            label26 = new Label();
            label12 = new Label();
            label2 = new Label();
            panel3 = new Panel();
            label1 = new Label();
            Finish = new ReaLTaiizor.Controls.Button();
            TagsGroupBox = new ReaLTaiizor.Controls.GroupBox();
            selectmaq = new ReaLTaiizor.Controls.AloneComboBox();
            manualTagGroup = new ReaLTaiizor.Controls.GroupBox();
            panel7 = new Panel();
            label22 = new Label();
            autoInsert = new ReaLTaiizor.Controls.Button();
            pnlEtiquetas = new ReaLTaiizor.Controls.GroupBox();
            contadorBox = new ReaLTaiizor.Controls.CyberGroupBox();
            contadorDeEtiquetas = new Label();
            textoEtiquetasNaoGeradas = new Label();
            adicionarEtiquetaManualmente = new ReaLTaiizor.Controls.CyberGroupBox();
            numEtiquetas = new ReaLTaiizor.Controls.ForeverNumeric();
            confirmar = new ReaLTaiizor.Controls.Button();
            RESET = new ReaLTaiizor.Controls.Button();
            modoCaptura = new ReaLTaiizor.Controls.GroupBox();
            canalGroupBox = new ReaLTaiizor.Controls.GroupBox();
            canalTextbox = new Label();
            iniciarCaptura = new ReaLTaiizor.Controls.Button();
            prontoparainiciarcapturatext = new Label();
            textoModocaptura = new Label();
            pauseImagem = new PictureBox();
            startImagem = new PictureBox();
            maquinatexto = new Label();
            ostexto = new Label();
            OS = new ReaLTaiizor.Controls.DungeonTextBox();
            capturaviapopuptext = new Label();
            dreamForm1 = new ReaLTaiizor.Forms.DreamForm();
            panel5 = new Panel();
            finalizarGroupbox = new ReaLTaiizor.Controls.GroupBox();
            timer1 = new System.Windows.Forms.Timer(components);
            TopMenu = new ReaLTaiizor.Controls.GroupBox();
            TopMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            menuLateral.SuspendLayout();
            automaticselectedmode.SuspendLayout();
            analiseMode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ss.SuspendLayout();
            metriLabel.SuspendLayout();
            gestaoDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)export).BeginInit();
            ((System.ComponentModel.ISupportInitialize)button1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)importarDados).BeginInit();
            dadosFechamento.SuspendLayout();
            TagsGroupBox.SuspendLayout();
            manualTagGroup.SuspendLayout();
            pnlEtiquetas.SuspendLayout();
            contadorBox.SuspendLayout();
            adicionarEtiquetaManualmente.SuspendLayout();
            modoCaptura.SuspendLayout();
            canalGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pauseImagem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)startImagem).BeginInit();
            dreamForm1.SuspendLayout();
            panel5.SuspendLayout();
            finalizarGroupbox.SuspendLayout();
            SuspendLayout();
            // 
            // TopMenu
            // 
            TopMenu.BackColor = Color.FromArgb(12, 22, 40);
            TopMenu.BackGColor = Color.FromArgb(12, 22, 40);
            TopMenu.BaseColor = Color.FromArgb(12, 22, 40);
            TopMenu.BorderColorG = Color.FromArgb(12, 22, 40);
            TopMenu.BorderColorH = Color.FromArgb(12, 22, 40);
            TopMenu.Controls.Add(MakeCottonName);
            TopMenu.Controls.Add(menuLateralButton);
            TopMenu.Controls.Add(pictureBox3);
            TopMenu.Controls.Add(nomeUsuario);
            TopMenu.Controls.Add(roleUsuario);
            TopMenu.Controls.Add(panel8);
            TopMenu.Controls.Add(foreverMinimize1);
            TopMenu.Controls.Add(foreverMaximize1);
            TopMenu.Controls.Add(foreverClose2);
            TopMenu.Controls.Add(versaoForm);
            TopMenu.Font = new Font("Tahoma", 9F);
            TopMenu.ForeColor = Color.FromArgb(53, 53, 53);
            TopMenu.HeaderColor = Color.FromArgb(12, 22, 40);
            TopMenu.Location = new Point(0, 0);
            TopMenu.MinimumSize = new Size(136, 50);
            TopMenu.Name = "TopMenu";
            TopMenu.Padding = new Padding(5, 28, 5, 5);
            TopMenu.Size = new Size(1369, 50);
            TopMenu.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            TopMenu.TabIndex = 55;
            TopMenu.MouseDown += barraTopo_MouseDown;
            // 
            // MakeCottonName
            // 
            MakeCottonName.AutoSize = true;
            MakeCottonName.Font = new Font("Franklin Gothic Demi Cond", 17F);
            MakeCottonName.ForeColor = Color.White;
            MakeCottonName.Location = new Point(11, 12);
            MakeCottonName.Name = "MakeCottonName";
            MakeCottonName.Size = new Size(127, 29);
            MakeCottonName.TabIndex = 0;
            MakeCottonName.Text = "Make Cotton";
            // 
            // menuLateralButton
            // 
            menuLateralButton.BackColor = Color.FromArgb(12, 22, 40);
            menuLateralButton.BorderColor = Color.FromArgb(12, 22, 40);
            menuLateralButton.EnteredBorderColor = Color.White;
            menuLateralButton.EnteredColor = Color.FromArgb(15, 29, 51);
            menuLateralButton.Font = new Font("Segoe UI", 13F);
            menuLateralButton.Image = null;
            menuLateralButton.ImageAlign = ContentAlignment.MiddleLeft;
            menuLateralButton.InactiveColor = Color.FromArgb(12, 22, 40);
            menuLateralButton.Location = new Point(192, 18);
            menuLateralButton.Name = "menuLateralButton";
            menuLateralButton.PressedBorderColor = Color.White;
            menuLateralButton.PressedColor = Color.Black;
            menuLateralButton.Size = new Size(79, 23);
            menuLateralButton.TabIndex = 104;
            menuLateralButton.Text = "Menu";
            menuLateralButton.TextAlignment = StringAlignment.Center;
            menuLateralButton.Click += menuLateralButton_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Enabled = false;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(1177, 6);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(35, 35);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 102;
            pictureBox3.TabStop = false;
            // 
            // nomeUsuario
            // 
            nomeUsuario.AutoSize = true;
            nomeUsuario.BackColor = Color.Transparent;
            nomeUsuario.Font = new Font("Tahoma", 11F);
            nomeUsuario.ForeColor = Color.Gray;
            nomeUsuario.Location = new Point(1215, 8);
            nomeUsuario.Name = "nomeUsuario";
            nomeUsuario.Size = new Size(45, 18);
            nomeUsuario.TabIndex = 101;
            nomeUsuario.Text = "nome";
            // 
            // roleUsuario
            // 
            roleUsuario.AutoSize = true;
            roleUsuario.BackColor = Color.Transparent;
            roleUsuario.Font = new Font("Tahoma", 7F);
            roleUsuario.ForeColor = Color.Gray;
            roleUsuario.Location = new Point(1218, 26);
            roleUsuario.Name = "roleUsuario";
            roleUsuario.Size = new Size(43, 12);
            roleUsuario.TabIndex = 100;
            roleUsuario.Text = "STATUS";
            // 
            // panel8
            // 
            panel8.BackColor = Color.Gray;
            panel8.Enabled = false;
            panel8.Location = new Point(185, 19);
            panel8.MaximumSize = new Size(1, 22);
            panel8.MinimumSize = new Size(1, 22);
            panel8.Name = "panel8";
            panel8.Size = new Size(1, 22);
            panel8.TabIndex = 99;
            // 
            // foreverMinimize1
            // 
            foreverMinimize1.Anchor = AnchorStyles.None;
            foreverMinimize1.BackColor = Color.FromArgb(12, 22, 40);
            foreverMinimize1.BaseColor = Color.FromArgb(12, 22, 40);
            foreverMinimize1.DefaultLocation = true;
            foreverMinimize1.DownColor = Color.FromArgb(12, 22, 40);
            foreverMinimize1.Font = new Font("Marlett", 12F);
            foreverMinimize1.Location = new Point(1291, 16);
            foreverMinimize1.Name = "foreverMinimize1";
            foreverMinimize1.OverColor = Color.FromArgb(30, 255, 255, 255);
            foreverMinimize1.Size = new Size(18, 18);
            foreverMinimize1.TabIndex = 95;
            foreverMinimize1.Text = "w";
            foreverMinimize1.TextColor = Color.FromArgb(243, 243, 243);
            // 
            // foreverMaximize1
            // 
            foreverMaximize1.Anchor = AnchorStyles.None;
            foreverMaximize1.BackColor = Color.FromArgb(12, 22, 40);
            foreverMaximize1.BaseColor = Color.FromArgb(12, 22, 40);
            foreverMaximize1.DefaultLocation = true;
            foreverMaximize1.DownColor = Color.FromArgb(30, 0, 0, 0);
            foreverMaximize1.Font = new Font("Marlett", 12F);
            foreverMaximize1.Location = new Point(1315, 16);
            foreverMaximize1.Name = "foreverMaximize1";
            foreverMaximize1.OverColor = Color.FromArgb(30, 255, 255, 255);
            foreverMaximize1.Size = new Size(18, 18);
            foreverMaximize1.TabIndex = 94;
            foreverMaximize1.Text = "foreverMaximize1";
            foreverMaximize1.TextColor = Color.FromArgb(243, 243, 243);
            // 
            // foreverClose2
            // 
            foreverClose2.Anchor = AnchorStyles.None;
            foreverClose2.BackColor = Color.FromArgb(12, 22, 40);
            foreverClose2.BaseColor = Color.FromArgb(12, 22, 40);
            foreverClose2.DefaultLocation = true;
            foreverClose2.DownColor = Color.FromArgb(30, 0, 0, 0);
            foreverClose2.Font = new Font("Marlett", 10F);
            foreverClose2.Location = new Point(1339, 16);
            foreverClose2.Name = "foreverClose2";
            foreverClose2.OverColor = Color.FromArgb(30, 255, 255, 255);
            foreverClose2.Size = new Size(18, 18);
            foreverClose2.TabIndex = 78;
            foreverClose2.Text = "foreverClose2";
            foreverClose2.TextColor = Color.FromArgb(243, 243, 243);
            // 
            // versaoForm
            // 
            versaoForm.AutoSize = true;
            versaoForm.Font = new Font("Tahoma", 8F);
            versaoForm.ForeColor = Color.White;
            versaoForm.Location = new Point(138, 23);
            versaoForm.Name = "versaoForm";
            versaoForm.Size = new Size(0, 13);
            versaoForm.TabIndex = 1;
            // 
            // menuLateral
            // 
            menuLateral.BackColor = Color.FromArgb(12, 22, 40);
            menuLateral.BackGColor = Color.FromArgb(12, 22, 40);
            menuLateral.BaseColor = Color.FromArgb(12, 22, 40);
            menuLateral.BorderColorG = Color.FromArgb(12, 22, 40);
            menuLateral.BorderColorH = Color.FromArgb(12, 22, 40);
            menuLateral.Controls.Add(panel4);
            menuLateral.Controls.Add(exibirFardosAnalisados);
            menuLateral.Controls.Add(label3);
            menuLateral.Controls.Add(selecionarVelocidadedeParametro);
            menuLateral.Controls.Add(exibirNotificacoes);
            menuLateral.Controls.Add(restartApplicationButton);
            menuLateral.Controls.Add(relatorios);
            menuLateral.Font = new Font("Tahoma", 9F);
            menuLateral.ForeColor = Color.FromArgb(53, 53, 53);
            menuLateral.HeaderColor = Color.Transparent;
            menuLateral.Location = new Point(0, 52);
            menuLateral.MinimumSize = new Size(136, 50);
            menuLateral.Name = "menuLateral";
            menuLateral.Padding = new Padding(5, 28, 5, 5);
            menuLateral.Size = new Size(1368, 55);
            menuLateral.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            menuLateral.TabIndex = 99;
            menuLateral.Visible = false;
            // 
            // panel4
            // 
            panel4.BackColor = Color.Gray;
            panel4.Enabled = false;
            panel4.Location = new Point(114, 19);
            panel4.MaximumSize = new Size(1, 22);
            panel4.MinimumSize = new Size(1, 22);
            panel4.Name = "panel4";
            panel4.Size = new Size(1, 22);
            panel4.TabIndex = 107;
            // 
            // exibirFardosAnalisados
            // 
            exibirFardosAnalisados.AutoSize = true;
            exibirFardosAnalisados.ForeColor = Color.White;
            exibirFardosAnalisados.Location = new Point(256, 21);
            exibirFardosAnalisados.Name = "exibirFardosAnalisados";
            exibirFardosAnalisados.Size = new Size(169, 18);
            exibirFardosAnalisados.TabIndex = 106;
            exibirFardosAnalisados.Text = "Desativar fardos analisados";
            exibirFardosAnalisados.UseVisualStyleBackColor = true;
            exibirFardosAnalisados.CheckedChanged += exibirFardosAnalisados_checked;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Tahoma", 7F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(499, 21);
            label3.Name = "label3";
            label3.Size = new Size(151, 12);
            label3.TabIndex = 101;
            label3.Text = "Velocidade de inserção de dados";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // selecionarVelocidadedeParametro
            // 
            selecionarVelocidadedeParametro.BackColor = Color.FromArgb(12, 22, 40);
            selecionarVelocidadedeParametro.DrawMode = DrawMode.OwnerDrawFixed;
            selecionarVelocidadedeParametro.DropDownStyle = ComboBoxStyle.DropDownList;
            selecionarVelocidadedeParametro.EnabledCalc = true;
            selecionarVelocidadedeParametro.FormattingEnabled = true;
            selecionarVelocidadedeParametro.ItemHeight = 20;
            selecionarVelocidadedeParametro.Items.AddRange(new object[] { "Lento", "Normal", "Rápido" });
            selecionarVelocidadedeParametro.Location = new Point(432, 16);
            selecionarVelocidadedeParametro.Name = "selecionarVelocidadedeParametro";
            selecionarVelocidadedeParametro.Size = new Size(61, 26);
            selecionarVelocidadedeParametro.TabIndex = 100;
            selecionarVelocidadedeParametro.SelectedIndexChanged += selecionarVelocidadedeParametro_SelectedIndexChanged;
            // 
            // exibirNotificacoes
            // 
            exibirNotificacoes.AutoSize = true;
            exibirNotificacoes.ForeColor = Color.White;
            exibirNotificacoes.Location = new Point(124, 21);
            exibirNotificacoes.Name = "exibirNotificacoes";
            exibirNotificacoes.Size = new Size(122, 18);
            exibirNotificacoes.TabIndex = 99;
            exibirNotificacoes.Text = "Exibir notificações";
            exibirNotificacoes.UseVisualStyleBackColor = true;
            // 
            // restartApplicationButton
            // 
            restartApplicationButton.BackColor = Color.FromArgb(29, 42, 63);
            restartApplicationButton.BorderColor = Color.Silver;
            restartApplicationButton.EnteredBorderColor = Color.FromArgb(192, 0, 0);
            restartApplicationButton.EnteredColor = Color.IndianRed;
            restartApplicationButton.Font = new Font("Microsoft Sans Serif", 10F);
            restartApplicationButton.Image = null;
            restartApplicationButton.ImageAlign = ContentAlignment.MiddleLeft;
            restartApplicationButton.InactiveColor = Color.FromArgb(12, 22, 40);
            restartApplicationButton.Location = new Point(1272, 12);
            restartApplicationButton.Name = "restartApplicationButton";
            restartApplicationButton.PressedBorderColor = Color.FromArgb(12, 22, 40);
            restartApplicationButton.PressedColor = Color.FromArgb(12, 22, 40);
            restartApplicationButton.Size = new Size(82, 30);
            restartApplicationButton.TabIndex = 96;
            restartApplicationButton.Text = "⟳ Restart";
            restartApplicationButton.TextAlignment = StringAlignment.Center;
            restartApplicationButton.Click += restartApplicationButton_Click;
            // 
            // relatorios
            // 
            relatorios.BackColor = Color.FromArgb(29, 42, 63);
            relatorios.BorderColor = Color.Silver;
            relatorios.EnteredBorderColor = Color.FromArgb(192, 255, 192);
            relatorios.EnteredColor = Color.FromArgb(12, 22, 40);
            relatorios.Font = new Font("Microsoft Sans Serif", 10F);
            relatorios.Image = null;
            relatorios.ImageAlign = ContentAlignment.MiddleLeft;
            relatorios.InactiveColor = Color.FromArgb(12, 22, 40);
            relatorios.Location = new Point(10, 12);
            relatorios.Name = "relatorios";
            relatorios.PressedBorderColor = Color.FromArgb(12, 22, 40);
            relatorios.PressedColor = Color.FromArgb(12, 22, 40);
            relatorios.Size = new Size(93, 30);
            relatorios.TabIndex = 98;
            relatorios.Text = "Relátorios";
            relatorios.TextAlignment = StringAlignment.Center;
            relatorios.Click += relatorios_Click;
            // 
            // automaticselectedmode
            // 
            automaticselectedmode.BackColor = Color.White;
            automaticselectedmode.BackGColor = Color.White;
            automaticselectedmode.BaseColor = Color.White;
            automaticselectedmode.BorderColorG = Color.FromArgb(159, 159, 161);
            automaticselectedmode.BorderColorH = Color.Transparent;
            automaticselectedmode.Controls.Add(porEtiq);
            automaticselectedmode.Controls.Add(porParam);
            automaticselectedmode.Enabled = false;
            automaticselectedmode.Font = new Font("Tahoma", 9F);
            automaticselectedmode.ForeColor = Color.FromArgb(53, 53, 53);
            automaticselectedmode.HeaderColor = Color.Transparent;
            automaticselectedmode.Location = new Point(411, 43);
            automaticselectedmode.MinimumSize = new Size(136, 50);
            automaticselectedmode.Name = "automaticselectedmode";
            automaticselectedmode.Padding = new Padding(5, 28, 5, 5);
            automaticselectedmode.Size = new Size(285, 50);
            automaticselectedmode.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            automaticselectedmode.TabIndex = 102;
            automaticselectedmode.Visible = false;
            // 
            // porEtiq
            // 
            porEtiq.BackColor = Color.FromArgb(244, 247, 251);
            porEtiq.BorderColor = Color.FromArgb(244, 247, 251);
            porEtiq.EnteredBorderColor = Color.FromArgb(244, 247, 251);
            porEtiq.EnteredColor = Color.FromArgb(15, 29, 51);
            porEtiq.Font = new Font("Segoe UI", 13F);
            porEtiq.Image = null;
            porEtiq.ImageAlign = ContentAlignment.MiddleLeft;
            porEtiq.InactiveColor = Color.White;
            porEtiq.Location = new Point(148, 12);
            porEtiq.Name = "porEtiq";
            porEtiq.PressedBorderColor = Color.FromArgb(192, 255, 192);
            porEtiq.PressedColor = Color.FromArgb(15, 29, 51);
            porEtiq.Size = new Size(137, 38);
            porEtiq.TabIndex = 99;
            porEtiq.Text = "Por etiqueta";
            porEtiq.TextAlignment = StringAlignment.Center;
            porEtiq.Click += selectPor;
            // 
            // porParam
            // 
            porParam.BackColor = Color.White;
            porParam.BorderColor = Color.White;
            porParam.EnteredBorderColor = Color.White;
            porParam.EnteredColor = Color.FromArgb(15, 29, 51);
            porParam.Font = new Font("Segoe UI", 13F);
            porParam.Image = null;
            porParam.ImageAlign = ContentAlignment.MiddleLeft;
            porParam.InactiveColor = Color.FromArgb(21, 27, 38);
            porParam.Location = new Point(1, 12);
            porParam.Name = "porParam";
            porParam.PressedBorderColor = Color.White;
            porParam.PressedColor = Color.Black;
            porParam.Size = new Size(149, 38);
            porParam.TabIndex = 98;
            porParam.Text = "Por parâmetro";
            porParam.TextAlignment = StringAlignment.Center;
            porParam.Click += selectPor;
            // 
            // analiseMode
            // 
            analiseMode.BackColor = Color.White;
            analiseMode.BackGColor = Color.White;
            analiseMode.BaseColor = Color.White;
            analiseMode.BorderColorG = Color.White;
            analiseMode.BorderColorH = Color.Transparent;
            analiseMode.Controls.Add(selecAutomatica);
            analiseMode.Controls.Add(selecManual);
            analiseMode.Font = new Font("Tahoma", 9F);
            analiseMode.ForeColor = Color.FromArgb(53, 53, 53);
            analiseMode.HeaderColor = Color.Transparent;
            analiseMode.Location = new Point(155, 43);
            analiseMode.MinimumSize = new Size(136, 50);
            analiseMode.Name = "analiseMode";
            analiseMode.Padding = new Padding(5, 28, 5, 5);
            analiseMode.Size = new Size(249, 50);
            analiseMode.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            analiseMode.TabIndex = 101;
            // 
            // selecAutomatica
            // 
            selecAutomatica.BackColor = Color.White;
            selecAutomatica.BorderColor = Color.White;
            selecAutomatica.EnteredBorderColor = Color.White;
            selecAutomatica.EnteredColor = Color.FromArgb(15, 29, 51);
            selecAutomatica.Font = new Font("Segoe UI", 13F);
            selecAutomatica.Image = null;
            selecAutomatica.ImageAlign = ContentAlignment.MiddleLeft;
            selecAutomatica.InactiveColor = Color.White;
            selecAutomatica.Location = new Point(118, 12);
            selecAutomatica.Name = "selecAutomatica";
            selecAutomatica.PressedBorderColor = Color.FromArgb(192, 255, 192);
            selecAutomatica.PressedColor = Color.FromArgb(15, 29, 51);
            selecAutomatica.Size = new Size(131, 38);
            selecAutomatica.TabIndex = 99;
            selecAutomatica.Text = "⚡ Automático";
            selecAutomatica.TextAlignment = StringAlignment.Center;
            selecAutomatica.Click += selectAnaliseMode;
            // 
            // selecManual
            // 
            selecManual.BackColor = Color.White;
            selecManual.BorderColor = Color.White;
            selecManual.EnteredBorderColor = Color.White;
            selecManual.EnteredColor = Color.FromArgb(15, 29, 51);
            selecManual.Font = new Font("Segoe UI", 13F);
            selecManual.Image = null;
            selecManual.ImageAlign = ContentAlignment.MiddleLeft;
            selecManual.InactiveColor = Color.FromArgb(21, 27, 38);
            selecManual.Location = new Point(1, 12);
            selecManual.Name = "selecManual";
            selecManual.PressedBorderColor = Color.White;
            selecManual.PressedColor = Color.Black;
            selecManual.Size = new Size(112, 38);
            selecManual.TabIndex = 98;
            selecManual.Text = "Manual";
            selecManual.TextAlignment = StringAlignment.Center;
            selecManual.Click += selectAnaliseMode;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.Silver;
            label14.Location = new Point(14, 62);
            label14.Name = "label14";
            label14.Size = new Size(136, 19);
            label14.TabIndex = 3;
            label14.Text = "MODO DE ANÁLISE";
            label14.TextAlign = ContentAlignment.TopCenter;
            // 
            // fardosText
            // 
            fardosText.BackColor = Color.White;
            fardosText.BorderColor = Color.FromArgb(64, 64, 64);
            fardosText.Enabled = false;
            fardosText.EnteredBorderColor = Color.FromArgb(29, 42, 63);
            fardosText.EnteredColor = Color.White;
            fardosText.Font = new Font("Microsoft Sans Serif", 11F);
            fardosText.Image = null;
            fardosText.ImageAlign = ContentAlignment.MiddleLeft;
            fardosText.InactiveColor = Color.White;
            fardosText.Location = new Point(1154, 59);
            fardosText.Name = "fardosText";
            fardosText.PressedBorderColor = Color.FromArgb(44, 61, 94);
            fardosText.PressedColor = Color.FromArgb(44, 61, 94);
            fardosText.Size = new Size(203, 34);
            fardosText.TabIndex = 79;
            fardosText.Text = "Fardos analisados 0";
            fardosText.TextAlignment = StringAlignment.Center;
            // 
            // label56
            // 
            label56.AutoSize = true;
            label56.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label56.Location = new Point(85, 187);
            label56.Name = "label56";
            label56.Size = new Size(101, 28);
            label56.TabIndex = 11;
            label56.Text = "Concluído";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(192, 48);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(35, 34);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 10;
            pictureBox4.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(85, 99);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(101, 86);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            // 
            // label37
            // 
            label37.AutoSize = true;
            label37.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label37.Location = new Point(81, 12);
            label37.Name = "label37";
            label37.Size = new Size(105, 28);
            label37.TabIndex = 2;
            label37.Text = "FINALIZAR";
            // 
            // btnGerarArquivo
            // 
            btnGerarArquivo.Customization = "";
            btnGerarArquivo.Font = new Font("Segoe UI", 9F);
            btnGerarArquivo.Image = null;
            btnGerarArquivo.Location = new Point(0, 0);
            btnGerarArquivo.Name = "btnGerarArquivo";
            btnGerarArquivo.NoRounding = false;
            btnGerarArquivo.Size = new Size(100, 45);
            btnGerarArquivo.TabIndex = 0;
            btnGerarArquivo.Transparent = false;
            // 
            // ss
            // 
            ss.BackColor = Color.Transparent;
            ss.BackGColor = Color.White;
            ss.BaseColor = Color.Transparent;
            ss.BorderColorG = Color.FromArgb(159, 159, 161);
            ss.BorderColorH = Color.Transparent;
            ss.Controls.Add(metriLabel);
            ss.Font = new Font("Tahoma", 9F);
            ss.ForeColor = Color.FromArgb(53, 53, 53);
            ss.HeaderColor = Color.Transparent;
            ss.Location = new Point(524, 3);
            ss.MinimumSize = new Size(136, 50);
            ss.Name = "ss";
            ss.Padding = new Padding(5, 28, 5, 5);
            ss.Size = new Size(838, 423);
            ss.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            ss.TabIndex = 0;
            // 
            // metriLabel
            // 
            metriLabel.BackColor = Color.White;
            metriLabel.Controls.Add(barra_horizontal2);
            metriLabel.Controls.Add(barra_horizontal3);
            metriLabel.Controls.Add(barra_horizontal4);
            metriLabel.Controls.Add(barra_horizontal5);
            metriLabel.Controls.Add(barra_horizontal6);
            metriLabel.Controls.Add(barra_horizontal7);
            metriLabel.Controls.Add(label13);
            metriLabel.Controls.Add(areaDefinidatext);
            metriLabel.Controls.Add(bDefinidatext);
            metriLabel.Controls.Add(areaDuplicate);
            metriLabel.Controls.Add(RD);
            metriLabel.Controls.Add(areaMin);
            metriLabel.Controls.Add(label29);
            metriLabel.Controls.Add(areaMax);
            metriLabel.Controls.Add(bDuplicate);
            metriLabel.Controls.Add(label21);
            metriLabel.Controls.Add(bMin);
            metriLabel.Controls.Add(rdDefinidatext);
            metriLabel.Controls.Add(bMax);
            metriLabel.Controls.Add(strDefinidatext);
            metriLabel.Controls.Add(rdDuplicate);
            metriLabel.Controls.Add(UNF);
            metriLabel.Controls.Add(rdMin);
            metriLabel.Controls.Add(rdMax);
            metriLabel.Controls.Add(strDuplicate);
            metriLabel.Controls.Add(unfDefinidatext);
            metriLabel.Controls.Add(strMin);
            metriLabel.Controls.Add(label9);
            metriLabel.Controls.Add(strMax);
            metriLabel.Controls.Add(unfDuplicate);
            metriLabel.Controls.Add(label7);
            metriLabel.Controls.Add(uiMin);
            metriLabel.Controls.Add(lenDefinidatext);
            metriLabel.Controls.Add(uiMax);
            metriLabel.Controls.Add(micDefinidatext);
            metriLabel.Controls.Add(lenDuplicate);
            metriLabel.Controls.Add(uhmlMin);
            metriLabel.Controls.Add(micDuplicate);
            metriLabel.Controls.Add(uhmlMax);
            metriLabel.Controls.Add(label10);
            metriLabel.Controls.Add(micMin);
            metriLabel.Controls.Add(label8);
            metriLabel.Controls.Add(micMax);
            metriLabel.Controls.Add(label5);
            metriLabel.Controls.Add(label4);
            metriLabel.Location = new Point(8, 13);
            metriLabel.Name = "metriLabel";
            metriLabel.Size = new Size(822, 402);
            metriLabel.TabIndex = 5;
            metriLabel.TabStop = false;
            // 
            // barra_horizontal2
            // 
            barra_horizontal2.BackColor = Color.Silver;
            barra_horizontal2.Enabled = false;
            barra_horizontal2.Location = new Point(20, 327);
            barra_horizontal2.MaximumSize = new Size(500, 1);
            barra_horizontal2.MinimumSize = new Size(700, 1);
            barra_horizontal2.Name = "barra_horizontal2";
            barra_horizontal2.Size = new Size(700, 1);
            barra_horizontal2.TabIndex = 91;
            // 
            // barra_horizontal3
            // 
            barra_horizontal3.BackColor = Color.Silver;
            barra_horizontal3.Enabled = false;
            barra_horizontal3.Location = new Point(20, 276);
            barra_horizontal3.MaximumSize = new Size(500, 1);
            barra_horizontal3.MinimumSize = new Size(700, 1);
            barra_horizontal3.Name = "barra_horizontal3";
            barra_horizontal3.Size = new Size(700, 1);
            barra_horizontal3.TabIndex = 90;
            // 
            // barra_horizontal4
            // 
            barra_horizontal4.BackColor = Color.Silver;
            barra_horizontal4.Enabled = false;
            barra_horizontal4.Location = new Point(21, 85);
            barra_horizontal4.MaximumSize = new Size(500, 1);
            barra_horizontal4.MinimumSize = new Size(700, 1);
            barra_horizontal4.Name = "barra_horizontal4";
            barra_horizontal4.Size = new Size(700, 1);
            barra_horizontal4.TabIndex = 92;
            // 
            // barra_horizontal5
            // 
            barra_horizontal5.BackColor = Color.Silver;
            barra_horizontal5.Enabled = false;
            barra_horizontal5.Location = new Point(21, 132);
            barra_horizontal5.MaximumSize = new Size(500, 1);
            barra_horizontal5.MinimumSize = new Size(700, 1);
            barra_horizontal5.Name = "barra_horizontal5";
            barra_horizontal5.Size = new Size(700, 1);
            barra_horizontal5.TabIndex = 91;
            // 
            // barra_horizontal6
            // 
            barra_horizontal6.BackColor = Color.Silver;
            barra_horizontal6.Enabled = false;
            barra_horizontal6.Location = new Point(21, 175);
            barra_horizontal6.MaximumSize = new Size(500, 1);
            barra_horizontal6.MinimumSize = new Size(700, 1);
            barra_horizontal6.Name = "barra_horizontal6";
            barra_horizontal6.Size = new Size(700, 1);
            barra_horizontal6.TabIndex = 90;
            // 
            // barra_horizontal7
            // 
            barra_horizontal7.BackColor = Color.Silver;
            barra_horizontal7.Enabled = false;
            barra_horizontal7.Location = new Point(21, 225);
            barra_horizontal7.MaximumSize = new Size(500, 1);
            barra_horizontal7.MinimumSize = new Size(700, 1);
            barra_horizontal7.Name = "barra_horizontal7";
            barra_horizontal7.Size = new Size(700, 1);
            barra_horizontal7.TabIndex = 89;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label13.ForeColor = Color.FromArgb(44, 70, 103);
            label13.Location = new Point(21, 341);
            label13.Name = "label13";
            label13.Size = new Size(45, 19);
            label13.TabIndex = 77;
            label13.Text = "AREA";
            // 
            // areaDefinidatext
            // 
            areaDefinidatext.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            areaDefinidatext.ForeColor = Color.Gray;
            areaDefinidatext.Location = new Point(646, 341);
            areaDefinidatext.Name = "areaDefinidatext";
            areaDefinidatext.Size = new Size(87, 20);
            areaDefinidatext.TabIndex = 76;
            areaDefinidatext.Text = "● Pendente";
            // 
            // bDefinidatext
            // 
            bDefinidatext.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bDefinidatext.ForeColor = Color.Gray;
            bDefinidatext.Location = new Point(646, 292);
            bDefinidatext.Name = "bDefinidatext";
            bDefinidatext.Size = new Size(87, 24);
            bDefinidatext.TabIndex = 76;
            bDefinidatext.Text = "● Pendente";
            // 
            // areaDuplicate
            // 
            areaDuplicate.AutoSize = true;
            areaDuplicate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            areaDuplicate.Location = new Point(589, 341);
            areaDuplicate.Name = "areaDuplicate";
            areaDuplicate.Size = new Size(23, 19);
            areaDuplicate.TabIndex = 63;
            areaDuplicate.Text = "⿻";
            // 
            // RD
            // 
            RD.AutoSize = true;
            RD.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            RD.ForeColor = Color.FromArgb(44, 70, 103);
            RD.Location = new Point(21, 240);
            RD.Name = "RD";
            RD.Size = new Size(28, 19);
            RD.TabIndex = 77;
            RD.Text = "RD";
            // 
            // areaMin
            // 
            areaMin.BackColor = Color.White;
            areaMin.Location = new Point(133, 339);
            areaMin.MaxLength = 2;
            areaMin.Name = "areaMin";
            areaMin.Size = new Size(201, 22);
            areaMin.TabIndex = 12;
            areaMin.Tag = "GrupoMin";
            areaMin.Click += AutoSelecionarTodoTexto;
            areaMin.KeyPress += FormatarTextBox;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label29.ForeColor = Color.FromArgb(44, 70, 103);
            label29.Location = new Point(21, 292);
            label29.Name = "label29";
            label29.Size = new Size(28, 19);
            label29.TabIndex = 18;
            label29.Text = "+B";
            // 
            // areaMax
            // 
            areaMax.BackColor = Color.White;
            areaMax.Location = new Point(355, 341);
            areaMax.MaxLength = 2;
            areaMax.Name = "areaMax";
            areaMax.Size = new Size(201, 22);
            areaMax.TabIndex = 13;
            areaMax.Tag = "GrupoMax";
            areaMax.Click += AutoSelecionarTodoTexto;
            areaMax.KeyPress += FormatarTextBox;
            // 
            // bDuplicate
            // 
            bDuplicate.AutoSize = true;
            bDuplicate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bDuplicate.Location = new Point(589, 289);
            bDuplicate.Name = "bDuplicate";
            bDuplicate.Size = new Size(23, 19);
            bDuplicate.TabIndex = 24;
            bDuplicate.Text = "⿻";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label21.ForeColor = Color.FromArgb(44, 70, 103);
            label21.Location = new Point(21, 189);
            label21.Name = "label21";
            label21.Size = new Size(34, 19);
            label21.TabIndex = 78;
            label21.Text = "STR";
            // 
            // bMin
            // 
            bMin.BackColor = Color.White;
            bMin.Location = new Point(133, 289);
            bMin.MaxLength = 3;
            bMin.Name = "bMin";
            bMin.Size = new Size(201, 22);
            bMin.TabIndex = 10;
            bMin.Tag = "GrupoMin";
            bMin.Click += AutoSelecionarTodoTexto;
            bMin.Enter += ClickCleanTextbox;
            bMin.KeyPress += FormatarTextBox;
            // 
            // rdDefinidatext
            // 
            rdDefinidatext.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdDefinidatext.ForeColor = Color.Gray;
            rdDefinidatext.Location = new Point(646, 243);
            rdDefinidatext.Name = "rdDefinidatext";
            rdDefinidatext.Size = new Size(87, 24);
            rdDefinidatext.TabIndex = 76;
            rdDefinidatext.Text = "● Pendente";
            // 
            // bMax
            // 
            bMax.BackColor = Color.White;
            bMax.Location = new Point(355, 289);
            bMax.MaxLength = 3;
            bMax.Name = "bMax";
            bMax.Size = new Size(201, 22);
            bMax.TabIndex = 11;
            bMax.Tag = "GrupoMax";
            bMax.Click += AutoSelecionarTodoTexto;
            bMax.Enter += ClickCleanTextbox;
            bMax.KeyPress += FormatarTextBox;
            // 
            // strDefinidatext
            // 
            strDefinidatext.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            strDefinidatext.ForeColor = Color.Gray;
            strDefinidatext.Location = new Point(646, 191);
            strDefinidatext.Name = "strDefinidatext";
            strDefinidatext.Size = new Size(87, 24);
            strDefinidatext.TabIndex = 76;
            strDefinidatext.Text = "● Pendente";
            // 
            // rdDuplicate
            // 
            rdDuplicate.AutoSize = true;
            rdDuplicate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdDuplicate.Location = new Point(589, 239);
            rdDuplicate.Name = "rdDuplicate";
            rdDuplicate.Size = new Size(23, 19);
            rdDuplicate.TabIndex = 23;
            rdDuplicate.Text = "⿻";
            // 
            // UNF
            // 
            UNF.AutoSize = true;
            UNF.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            UNF.ForeColor = Color.FromArgb(44, 70, 103);
            UNF.Location = new Point(21, 146);
            UNF.Name = "UNF";
            UNF.Size = new Size(37, 19);
            UNF.TabIndex = 79;
            UNF.Text = "UNF";
            // 
            // rdMin
            // 
            rdMin.BackColor = Color.White;
            rdMin.Location = new Point(133, 239);
            rdMin.MaxLength = 3;
            rdMin.Name = "rdMin";
            rdMin.Size = new Size(203, 22);
            rdMin.TabIndex = 8;
            rdMin.Tag = "GrupoMin";
            rdMin.Click += AutoSelecionarTodoTexto;
            rdMin.KeyPress += FormatarTextBox;
            // 
            // rdMax
            // 
            rdMax.BackColor = Color.White;
            rdMax.Location = new Point(355, 239);
            rdMax.MaxLength = 3;
            rdMax.Name = "rdMax";
            rdMax.Size = new Size(201, 22);
            rdMax.TabIndex = 9;
            rdMax.Tag = "GrupoMax";
            rdMax.Click += AutoSelecionarTodoTexto;
            rdMax.KeyPress += FormatarTextBox;
            // 
            // strDuplicate
            // 
            strDuplicate.AutoSize = true;
            strDuplicate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            strDuplicate.Location = new Point(589, 190);
            strDuplicate.Name = "strDuplicate";
            strDuplicate.Size = new Size(23, 19);
            strDuplicate.TabIndex = 22;
            strDuplicate.Text = "⿻";
            // 
            // unfDefinidatext
            // 
            unfDefinidatext.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            unfDefinidatext.ForeColor = Color.Gray;
            unfDefinidatext.Location = new Point(646, 148);
            unfDefinidatext.Name = "unfDefinidatext";
            unfDefinidatext.Size = new Size(87, 24);
            unfDefinidatext.TabIndex = 76;
            unfDefinidatext.Text = "● Pendente";
            // 
            // strMin
            // 
            strMin.BackColor = Color.White;
            strMin.Location = new Point(133, 188);
            strMin.MaxLength = 3;
            strMin.Name = "strMin";
            strMin.Size = new Size(202, 22);
            strMin.TabIndex = 6;
            strMin.Tag = "GrupoMin";
            strMin.Click += AutoSelecionarTodoTexto;
            strMin.KeyPress += FormatarTextBox;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(44, 70, 103);
            label9.Location = new Point(21, 96);
            label9.Name = "label9";
            label9.Size = new Size(34, 19);
            label9.TabIndex = 80;
            label9.Text = "LEN";
            // 
            // strMax
            // 
            strMax.BackColor = Color.White;
            strMax.Location = new Point(355, 189);
            strMax.MaxLength = 3;
            strMax.Name = "strMax";
            strMax.Size = new Size(201, 22);
            strMax.TabIndex = 7;
            strMax.Tag = "GrupoMax";
            strMax.Click += AutoSelecionarTodoTexto;
            strMax.KeyPress += FormatarTextBox;
            // 
            // unfDuplicate
            // 
            unfDuplicate.AutoSize = true;
            unfDuplicate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            unfDuplicate.Location = new Point(589, 142);
            unfDuplicate.Name = "unfDuplicate";
            unfDuplicate.Size = new Size(23, 19);
            unfDuplicate.TabIndex = 21;
            unfDuplicate.Text = "⿻";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(44, 70, 103);
            label7.Location = new Point(21, 52);
            label7.Name = "label7";
            label7.Size = new Size(35, 19);
            label7.TabIndex = 81;
            label7.Text = "MIC";
            // 
            // uiMin
            // 
            uiMin.BackColor = Color.White;
            uiMin.Location = new Point(133, 143);
            uiMin.MaxLength = 3;
            uiMin.Name = "uiMin";
            uiMin.Size = new Size(201, 22);
            uiMin.TabIndex = 4;
            uiMin.Tag = "GrupoMin";
            uiMin.Click += AutoSelecionarTodoTexto;
            uiMin.KeyPress += FormatarTextBox;
            // 
            // lenDefinidatext
            // 
            lenDefinidatext.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lenDefinidatext.ForeColor = Color.Gray;
            lenDefinidatext.Location = new Point(646, 100);
            lenDefinidatext.Name = "lenDefinidatext";
            lenDefinidatext.Size = new Size(87, 24);
            lenDefinidatext.TabIndex = 76;
            lenDefinidatext.Text = "● Pendente";
            // 
            // uiMax
            // 
            uiMax.BackColor = Color.White;
            uiMax.Location = new Point(355, 141);
            uiMax.MaxLength = 3;
            uiMax.Name = "uiMax";
            uiMax.Size = new Size(201, 22);
            uiMax.TabIndex = 5;
            uiMax.Tag = "GrupoMax";
            uiMax.Click += AutoSelecionarTodoTexto;
            uiMax.KeyPress += FormatarTextBox;
            // 
            // micDefinidatext
            // 
            micDefinidatext.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            micDefinidatext.ForeColor = Color.Gray;
            micDefinidatext.Location = new Point(646, 54);
            micDefinidatext.Name = "micDefinidatext";
            micDefinidatext.Size = new Size(87, 24);
            micDefinidatext.TabIndex = 76;
            micDefinidatext.Text = "● Pendente";
            // 
            // lenDuplicate
            // 
            lenDuplicate.AutoSize = true;
            lenDuplicate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lenDuplicate.Location = new Point(589, 94);
            lenDuplicate.Name = "lenDuplicate";
            lenDuplicate.Size = new Size(23, 19);
            lenDuplicate.TabIndex = 20;
            lenDuplicate.Text = "⿻";
            // 
            // uhmlMin
            // 
            uhmlMin.BackColor = Color.White;
            uhmlMin.Location = new Point(133, 97);
            uhmlMin.MaxLength = 4;
            uhmlMin.Name = "uhmlMin";
            uhmlMin.Size = new Size(201, 22);
            uhmlMin.TabIndex = 2;
            uhmlMin.Tag = "GrupoMin";
            uhmlMin.Click += AutoSelecionarTodoTexto;
            uhmlMin.KeyPress += FormatarTextBox;
            // 
            // micDuplicate
            // 
            micDuplicate.AutoSize = true;
            micDuplicate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            micDuplicate.Location = new Point(589, 52);
            micDuplicate.Name = "micDuplicate";
            micDuplicate.Size = new Size(23, 19);
            micDuplicate.TabIndex = 19;
            micDuplicate.Text = "⿻";
            // 
            // uhmlMax
            // 
            uhmlMax.BackColor = Color.White;
            uhmlMax.Location = new Point(355, 97);
            uhmlMax.MaxLength = 4;
            uhmlMax.Name = "uhmlMax";
            uhmlMax.Size = new Size(201, 22);
            uhmlMax.TabIndex = 3;
            uhmlMax.Tag = "GrupoMax";
            uhmlMax.Click += AutoSelecionarTodoTexto;
            uhmlMax.KeyPress += FormatarTextBox;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Tahoma", 7F);
            label10.ForeColor = Color.Gray;
            label10.Location = new Point(661, 24);
            label10.Name = "label10";
            label10.Size = new Size(43, 12);
            label10.TabIndex = 88;
            label10.Text = "STATUS";
            // 
            // micMin
            // 
            micMin.BackColor = Color.White;
            micMin.Location = new Point(133, 51);
            micMin.MaxLength = 3;
            micMin.Name = "micMin";
            micMin.Size = new Size(201, 22);
            micMin.TabIndex = 0;
            micMin.Tag = "GrupoMin";
            micMin.Click += AutoSelecionarTodoTexto;
            micMin.KeyPress += FormatarTextBox;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Tahoma", 7F);
            label8.ForeColor = Color.FromArgb(44, 70, 103);
            label8.Location = new Point(350, 28);
            label8.Name = "label8";
            label8.Size = new Size(46, 12);
            label8.TabIndex = 79;
            label8.Text = "MÁXIMO";
            // 
            // micMax
            // 
            micMax.BackColor = Color.White;
            micMax.Location = new Point(355, 51);
            micMax.MaxLength = 3;
            micMax.Name = "micMax";
            micMax.Size = new Size(201, 22);
            micMax.TabIndex = 1;
            micMax.Tag = "GrupoMax";
            micMax.Click += AutoSelecionarTodoTexto;
            micMax.KeyPress += FormatarTextBox;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Tahoma", 7F);
            label5.ForeColor = Color.FromArgb(44, 70, 103);
            label5.Location = new Point(131, 28);
            label5.Name = "label5";
            label5.Size = new Size(44, 12);
            label5.TabIndex = 78;
            label5.Text = "MÍNIMO";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Tahoma", 7F);
            label4.ForeColor = Color.FromArgb(44, 70, 103);
            label4.Location = new Point(20, 28);
            label4.Name = "label4";
            label4.Size = new Size(65, 12);
            label4.TabIndex = 74;
            label4.Text = "PARAMETRO";
            // 
            // gestaoDados
            // 
            gestaoDados.BackColor = Color.Transparent;
            gestaoDados.BackGColor = Color.White;
            gestaoDados.BaseColor = Color.Transparent;
            gestaoDados.BorderColorG = Color.Silver;
            gestaoDados.BorderColorH = Color.Transparent;
            gestaoDados.Controls.Add(label11);
            gestaoDados.Controls.Add(label15);
            gestaoDados.Controls.Add(pictureBox1);
            gestaoDados.Controls.Add(panel1);
            gestaoDados.Controls.Add(label31);
            gestaoDados.Controls.Add(export);
            gestaoDados.Controls.Add(label32);
            gestaoDados.Controls.Add(label19);
            gestaoDados.Controls.Add(button1);
            gestaoDados.Controls.Add(label20);
            gestaoDados.Controls.Add(label17);
            gestaoDados.Controls.Add(importarDados);
            gestaoDados.Controls.Add(button4);
            gestaoDados.Controls.Add(label16);
            gestaoDados.Controls.Add(button3);
            gestaoDados.Controls.Add(button2);
            gestaoDados.Controls.Add(label18);
            gestaoDados.Controls.Add(button5);
            gestaoDados.Font = new Font("Tahoma", 9F);
            gestaoDados.ForeColor = Color.FromArgb(53, 53, 53);
            gestaoDados.HeaderColor = Color.Transparent;
            gestaoDados.Location = new Point(524, 421);
            gestaoDados.MinimumSize = new Size(136, 50);
            gestaoDados.Name = "gestaoDados";
            gestaoDados.Padding = new Padding(5, 28, 5, 5);
            gestaoDados.Size = new Size(296, 196);
            gestaoDados.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            gestaoDados.TabIndex = 10;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Enabled = false;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(53, 53, 53);
            label11.Location = new Point(201, 64);
            label11.Name = "label11";
            label11.Size = new Size(59, 21);
            label11.TabIndex = 98;
            label11.Text = "Limpar";
            label11.TextAlign = ContentAlignment.TopCenter;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.Transparent;
            label15.Enabled = false;
            label15.Font = new Font("Tahoma", 7F);
            label15.ForeColor = Color.Gray;
            label15.Location = new Point(205, 85);
            label15.Name = "label15";
            label15.Size = new Size(74, 12);
            label15.TabIndex = 97;
            label15.Text = "Limpar métricas";
            // 
            // pictureBox1
            // 
            pictureBox1.Enabled = false;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(162, 64);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(35, 35);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 96;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Highlight;
            panel1.Enabled = false;
            panel1.Location = new Point(17, 23);
            panel1.MaximumSize = new Size(4, 15);
            panel1.MinimumSize = new Size(4, 15);
            panel1.Name = "panel1";
            panel1.Size = new Size(4, 15);
            panel1.TabIndex = 95;
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Enabled = false;
            label31.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label31.ForeColor = Color.FromArgb(53, 53, 53);
            label31.Location = new Point(205, 120);
            label31.Name = "label31";
            label31.Size = new Size(55, 21);
            label31.TabIndex = 91;
            label31.Text = "Excluir";
            label31.TextAlign = ContentAlignment.TopCenter;
            // 
            // export
            // 
            export.Enabled = false;
            export.Image = (Image)resources.GetObject("export.Image");
            export.Location = new Point(17, 121);
            export.Name = "export";
            export.Size = new Size(35, 35);
            export.SizeMode = PictureBoxSizeMode.Zoom;
            export.TabIndex = 92;
            export.TabStop = false;
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.BackColor = Color.Transparent;
            label32.Enabled = false;
            label32.Font = new Font("Tahoma", 7F);
            label32.ForeColor = Color.Gray;
            label32.Location = new Point(205, 142);
            label32.Name = "label32";
            label32.Size = new Size(56, 12);
            label32.TabIndex = 89;
            label32.Text = "Excluir logs";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Enabled = false;
            label19.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.FromArgb(53, 53, 53);
            label19.Location = new Point(56, 122);
            label19.Name = "label19";
            label19.Size = new Size(68, 21);
            label19.TabIndex = 93;
            label19.Text = "Exportar";
            label19.TextAlign = ContentAlignment.TopCenter;
            // 
            // button1
            // 
            button1.Enabled = false;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(162, 120);
            button1.Name = "button1";
            button1.Size = new Size(35, 35);
            button1.SizeMode = PictureBoxSizeMode.Zoom;
            button1.TabIndex = 71;
            button1.TabStop = false;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.BackColor = Color.Transparent;
            label20.Enabled = false;
            label20.Font = new Font("Tahoma", 7F);
            label20.ForeColor = Color.Gray;
            label20.Location = new Point(57, 143);
            label20.Name = "label20";
            label20.Size = new Size(72, 12);
            label20.TabIndex = 92;
            label20.Text = "Salvar métricas";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Enabled = false;
            label17.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.ForeColor = Color.FromArgb(53, 53, 53);
            label17.Location = new Point(56, 64);
            label17.Name = "label17";
            label17.Size = new Size(71, 21);
            label17.TabIndex = 91;
            label17.Text = "Importar";
            label17.TextAlign = ContentAlignment.TopCenter;
            // 
            // importarDados
            // 
            importarDados.Enabled = false;
            importarDados.Image = (Image)resources.GetObject("importarDados.Image");
            importarDados.Location = new Point(17, 62);
            importarDados.Name = "importarDados";
            importarDados.Size = new Size(35, 34);
            importarDados.SizeMode = PictureBoxSizeMode.Zoom;
            importarDados.TabIndex = 78;
            importarDados.TabStop = false;
            // 
            // button4
            // 
            button4.BackColor = Color.White;
            button4.BorderColor = Color.Silver;
            button4.EnteredBorderColor = Color.FromArgb(44, 70, 103);
            button4.EnteredColor = Color.White;
            button4.Font = new Font("Microsoft Sans Serif", 12F);
            button4.Image = null;
            button4.ImageAlign = ContentAlignment.MiddleLeft;
            button4.InactiveColor = Color.FromArgb(250, 251, 252);
            button4.Location = new Point(153, 114);
            button4.Name = "button4";
            button4.PressedBorderColor = Color.FromArgb(44, 70, 103);
            button4.PressedColor = Color.White;
            button4.Size = new Size(134, 51);
            button4.TabIndex = 80;
            button4.TextAlignment = StringAlignment.Center;
            button4.Click += DeletFilesButton_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = Color.Transparent;
            label16.Enabled = false;
            label16.Font = new Font("Tahoma", 7F);
            label16.ForeColor = Color.Gray;
            label16.Location = new Point(57, 85);
            label16.Name = "label16";
            label16.Size = new Size(83, 12);
            label16.TabIndex = 89;
            label16.Text = "Carregar arquivo";
            // 
            // button3
            // 
            button3.BackColor = Color.White;
            button3.BorderColor = Color.Silver;
            button3.EnteredBorderColor = Color.FromArgb(44, 70, 103);
            button3.EnteredColor = Color.White;
            button3.Font = new Font("Microsoft Sans Serif", 12F);
            button3.Image = null;
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.InactiveColor = Color.FromArgb(250, 251, 252);
            button3.Location = new Point(11, 114);
            button3.Name = "button3";
            button3.PressedBorderColor = Color.FromArgb(44, 70, 103);
            button3.PressedColor = Color.White;
            button3.Size = new Size(131, 51);
            button3.TabIndex = 78;
            button3.TextAlignment = StringAlignment.Center;
            button3.Click += exportarDadosParam;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.BorderColor = Color.Silver;
            button2.EnteredBorderColor = Color.FromArgb(44, 70, 103);
            button2.EnteredColor = Color.White;
            button2.Font = new Font("Microsoft Sans Serif", 12F);
            button2.Image = null;
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.InactiveColor = Color.FromArgb(250, 251, 252);
            button2.Location = new Point(11, 55);
            button2.Name = "button2";
            button2.PressedBorderColor = Color.FromArgb(44, 70, 103);
            button2.PressedColor = Color.White;
            button2.Size = new Size(131, 50);
            button2.TabIndex = 77;
            button2.TextAlignment = StringAlignment.Center;
            button2.Click += importarDadosParam;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = Color.Transparent;
            label18.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.FromArgb(44, 70, 103);
            label18.Location = new Point(24, 21);
            label18.Name = "label18";
            label18.Size = new Size(124, 17);
            label18.TabIndex = 76;
            label18.Text = "GESTÃO DE DADOS";
            // 
            // button5
            // 
            button5.BackColor = Color.White;
            button5.BorderColor = Color.Silver;
            button5.EnteredBorderColor = Color.FromArgb(44, 70, 103);
            button5.EnteredColor = Color.White;
            button5.Font = new Font("Microsoft Sans Serif", 12F);
            button5.Image = null;
            button5.ImageAlign = ContentAlignment.MiddleLeft;
            button5.InactiveColor = Color.FromArgb(250, 251, 252);
            button5.Location = new Point(153, 55);
            button5.Name = "button5";
            button5.PressedBorderColor = Color.FromArgb(44, 70, 103);
            button5.PressedColor = Color.White;
            button5.Size = new Size(134, 50);
            button5.TabIndex = 79;
            button5.TextAlignment = StringAlignment.Center;
            button5.ClientSizeChanged += Clean_Click;
            // 
            // dadosFechamento
            // 
            dadosFechamento.BackColor = Color.Transparent;
            dadosFechamento.BackGColor = Color.White;
            dadosFechamento.BaseColor = Color.Transparent;
            dadosFechamento.BorderColorG = Color.Silver;
            dadosFechamento.BorderColorH = Color.Transparent;
            dadosFechamento.Controls.Add(saveauto);
            dadosFechamento.Controls.Add(panel2);
            dadosFechamento.Controls.Add(hourBox);
            dadosFechamento.Controls.Add(label46);
            dadosFechamento.Controls.Add(DATA);
            dadosFechamento.Controls.Add(label26);
            dadosFechamento.Controls.Add(label12);
            dadosFechamento.Font = new Font("Tahoma", 9F);
            dadosFechamento.ForeColor = Color.FromArgb(53, 53, 53);
            dadosFechamento.HeaderColor = Color.Transparent;
            dadosFechamento.Location = new Point(827, 421);
            dadosFechamento.MinimumSize = new Size(136, 50);
            dadosFechamento.Name = "dadosFechamento";
            dadosFechamento.Padding = new Padding(5, 28, 5, 5);
            dadosFechamento.Size = new Size(532, 100);
            dadosFechamento.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            dadosFechamento.TabIndex = 72;
            // 
            // saveauto
            // 
            saveauto.BackColor = Color.White;
            saveauto.Checked = false;
            saveauto.CheckedBackColor = Color.FromArgb(224, 224, 224);
            saveauto.CheckedBorderColor = Color.Gray;
            saveauto.CheckedDisabledColor = Color.FromArgb(0, 0, 192);
            saveauto.CheckedEnabledColor = Color.Blue;
            saveauto.Enable = false;
            saveauto.Enabled = false;
            saveauto.Font = new Font("Microsoft Sans Serif", 9F);
            saveauto.ForeColor = Color.FromArgb(116, 125, 132);
            saveauto.Location = new Point(350, 31);
            saveauto.Name = "saveauto";
            saveauto.Size = new Size(130, 16);
            saveauto.TabIndex = 12;
            saveauto.Text = "Save automático";
            saveauto.Visible = false;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Highlight;
            panel2.Enabled = false;
            panel2.Location = new Point(10, 22);
            panel2.MaximumSize = new Size(4, 15);
            panel2.MinimumSize = new Size(4, 15);
            panel2.Name = "panel2";
            panel2.Size = new Size(4, 15);
            panel2.TabIndex = 96;
            // 
            // hourBox
            // 
            hourBox.BackColor = Color.White;
            hourBox.BorderColor = Color.FromArgb(180, 180, 180);
            hourBox.EdgeColor = Color.White;
            hourBox.Font = new Font("Tahoma", 12F);
            hourBox.ForeColor = Color.DimGray;
            hourBox.Location = new Point(276, 61);
            hourBox.MaxLength = 4;
            hourBox.Multiline = false;
            hourBox.Name = "hourBox";
            hourBox.ReadOnly = false;
            hourBox.Size = new Size(237, 30);
            hourBox.TabIndex = 94;
            hourBox.TextAlignment = HorizontalAlignment.Center;
            hourBox.UseSystemPasswordChar = false;
            hourBox.Click += AutoSelecionarTodoTexto;
            hourBox.Leave += FormatarTextBox;
            // 
            // label46
            // 
            label46.AutoSize = true;
            label46.BackColor = Color.Transparent;
            label46.Font = new Font("Tahoma", 8F);
            label46.ForeColor = Color.Gray;
            label46.Location = new Point(17, 44);
            label46.Name = "label46";
            label46.Size = new Size(34, 13);
            label46.TabIndex = 93;
            label46.Text = "DATA";
            // 
            // DATA
            // 
            DATA.BackColor = Color.White;
            DATA.BorderColor = Color.FromArgb(180, 180, 180);
            DATA.EdgeColor = Color.White;
            DATA.Font = new Font("Tahoma", 12F);
            DATA.ForeColor = Color.Black;
            DATA.Location = new Point(17, 61);
            DATA.MaxLength = 4;
            DATA.Multiline = false;
            DATA.Name = "DATA";
            DATA.ReadOnly = false;
            DATA.Size = new Size(234, 30);
            DATA.TabIndex = 92;
            DATA.TextAlignment = HorizontalAlignment.Center;
            DATA.UseSystemPasswordChar = false;
            DATA.Click += AutoSelecionarTodoTexto;
            DATA.Leave += FormatarTextBox;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.BackColor = Color.Transparent;
            label26.Font = new Font("Tahoma", 8F);
            label26.ForeColor = Color.Gray;
            label26.Location = new Point(276, 44);
            label26.Name = "label26";
            label26.Size = new Size(36, 13);
            label26.TabIndex = 90;
            label26.Text = "HORA";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.FromArgb(44, 70, 103);
            label12.Location = new Point(17, 20);
            label12.Name = "label12";
            label12.Size = new Size(173, 19);
            label12.TabIndex = 75;
            label12.Text = "DADOS DE FECHAMENTO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Tahoma", 8F);
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(19, 36);
            label2.Name = "label2";
            label2.Size = new Size(299, 13);
            label2.TabIndex = 99;
            label2.Text = "Registra os dados coletados e encerra a análise deste fardo.";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Highlight;
            panel3.Enabled = false;
            panel3.Location = new Point(10, 22);
            panel3.MaximumSize = new Size(4, 15);
            panel3.MinimumSize = new Size(4, 15);
            panel3.Name = "panel3";
            panel3.Size = new Size(4, 15);
            panel3.TabIndex = 98;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(44, 70, 103);
            label1.Location = new Point(17, 18);
            label1.Name = "label1";
            label1.Size = new Size(126, 19);
            label1.TabIndex = 97;
            label1.Text = "FINALIZAR FARDO";
            // 
            // Finish
            // 
            Finish.BackColor = Color.White;
            Finish.BorderColor = Color.FromArgb(64, 64, 64);
            Finish.EnteredBorderColor = Color.FromArgb(192, 255, 192);
            Finish.EnteredColor = Color.FromArgb(23, 85, 71);
            Finish.Font = new Font("Microsoft Sans Serif", 12F);
            Finish.Image = null;
            Finish.ImageAlign = ContentAlignment.MiddleLeft;
            Finish.InactiveColor = Color.FromArgb(29, 104, 91);
            Finish.Location = new Point(19, 59);
            Finish.Name = "Finish";
            Finish.PressedBorderColor = Color.FromArgb(23, 85, 71);
            Finish.PressedColor = Color.FromArgb(23, 85, 71);
            Finish.Size = new Size(494, 34);
            Finish.TabIndex = 42;
            Finish.Text = "✓ FINALIZAR";
            Finish.TextAlignment = StringAlignment.Center;
            Finish.Click += btnGerarArquivo_Click;
            // 
            // TagsGroupBox
            // 
            TagsGroupBox.BackColor = Color.White;
            TagsGroupBox.BackGColor = Color.White;
            TagsGroupBox.BaseColor = Color.FromArgb(244, 247, 251);
            TagsGroupBox.BorderColorG = Color.FromArgb(159, 159, 161);
            TagsGroupBox.BorderColorH = Color.Transparent;
            TagsGroupBox.Controls.Add(selectmaq);
            TagsGroupBox.Controls.Add(manualTagGroup);
            TagsGroupBox.Controls.Add(modoCaptura);
            TagsGroupBox.Controls.Add(maquinatexto);
            TagsGroupBox.Controls.Add(ostexto);
            TagsGroupBox.Controls.Add(OS);
            TagsGroupBox.Controls.Add(capturaviapopuptext);
            TagsGroupBox.Font = new Font("Tahoma", 9F);
            TagsGroupBox.ForeColor = Color.FromArgb(53, 53, 53);
            TagsGroupBox.HeaderColor = Color.Transparent;
            TagsGroupBox.Location = new Point(9, 3);
            TagsGroupBox.MinimumSize = new Size(136, 50);
            TagsGroupBox.Name = "TagsGroupBox";
            TagsGroupBox.Padding = new Padding(5, 28, 5, 5);
            TagsGroupBox.Size = new Size(507, 423);
            TagsGroupBox.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            TagsGroupBox.TabIndex = 11;
            // 
            // selectmaq
            // 
            selectmaq.DrawMode = DrawMode.OwnerDrawFixed;
            selectmaq.DropDownStyle = ComboBoxStyle.DropDownList;
            selectmaq.EnabledCalc = true;
            selectmaq.FormattingEnabled = true;
            selectmaq.ItemHeight = 20;
            selectmaq.Items.AddRange(new object[] { "Selecionar máquina...", "[Manual] Uster", "[Manual] Premier", "[Auto] Uster [1]", "[Auto] Premier [2]", "[Auto] Premier [3]", "[Auto] Premier [4]", "[Auto] Premier [5]", "[Auto] Premier [6]" });
            selectmaq.Location = new Point(249, 37);
            selectmaq.Name = "selectmaq";
            selectmaq.Size = new Size(230, 26);
            selectmaq.TabIndex = 92;
            // 
            // manualTagGroup
            // 
            manualTagGroup.BackColor = Color.FromArgb(251, 252, 253);
            manualTagGroup.BackGColor = Color.White;
            manualTagGroup.BaseColor = Color.FromArgb(251, 252, 253);
            manualTagGroup.BorderColorG = Color.Silver;
            manualTagGroup.BorderColorH = Color.Transparent;
            manualTagGroup.Controls.Add(panel7);
            manualTagGroup.Controls.Add(label22);
            manualTagGroup.Controls.Add(autoInsert);
            manualTagGroup.Controls.Add(pnlEtiquetas);
            manualTagGroup.Controls.Add(adicionarEtiquetaManualmente);
            manualTagGroup.Controls.Add(confirmar);
            manualTagGroup.Controls.Add(RESET);
            manualTagGroup.Font = new Font("Tahoma", 9F);
            manualTagGroup.ForeColor = Color.White;
            manualTagGroup.HeaderColor = Color.Transparent;
            manualTagGroup.Location = new Point(5, 72);
            manualTagGroup.MinimumSize = new Size(136, 50);
            manualTagGroup.Name = "manualTagGroup";
            manualTagGroup.Padding = new Padding(5, 28, 5, 5);
            manualTagGroup.Size = new Size(495, 343);
            manualTagGroup.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            manualTagGroup.TabIndex = 53;
            // 
            // panel7
            // 
            panel7.BackColor = SystemColors.Highlight;
            panel7.Enabled = false;
            panel7.Location = new Point(13, 33);
            panel7.MaximumSize = new Size(4, 15);
            panel7.MinimumSize = new Size(4, 15);
            panel7.Name = "panel7";
            panel7.Size = new Size(4, 15);
            panel7.TabIndex = 97;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.BackColor = Color.Transparent;
            label22.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.ForeColor = Color.FromArgb(44, 70, 103);
            label22.Location = new Point(20, 31);
            label22.Name = "label22";
            label22.Size = new Size(74, 17);
            label22.TabIndex = 96;
            label22.Text = "ETIQUETAS";
            // 
            // autoInsert
            // 
            autoInsert.BackColor = Color.White;
            autoInsert.BorderColor = Color.Silver;
            autoInsert.Enabled = false;
            autoInsert.EnteredBorderColor = Color.Gray;
            autoInsert.EnteredColor = Color.WhiteSmoke;
            autoInsert.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            autoInsert.Image = null;
            autoInsert.ImageAlign = ContentAlignment.MiddleLeft;
            autoInsert.InactiveColor = Color.White;
            autoInsert.Location = new Point(10, 67);
            autoInsert.Name = "autoInsert";
            autoInsert.PressedBorderColor = Color.Gray;
            autoInsert.PressedColor = Color.WhiteSmoke;
            autoInsert.Size = new Size(472, 25);
            autoInsert.TabIndex = 17;
            autoInsert.Text = "↻ Auto-preencher";
            autoInsert.TextAlignment = StringAlignment.Center;
            autoInsert.Click += AutoInsertTags;
            // 
            // pnlEtiquetas
            // 
            pnlEtiquetas.AutoScroll = true;
            pnlEtiquetas.BackColor = Color.FromArgb(238, 246, 250);
            pnlEtiquetas.BackGColor = Color.FromArgb(238, 246, 250);
            pnlEtiquetas.BaseColor = Color.FromArgb(251, 252, 253);
            pnlEtiquetas.BorderColorG = Color.FromArgb(159, 159, 161);
            pnlEtiquetas.BorderColorH = Color.Transparent;
            pnlEtiquetas.Controls.Add(contadorBox);
            pnlEtiquetas.Controls.Add(textoEtiquetasNaoGeradas);
            pnlEtiquetas.Font = new Font("Tahoma", 9F);
            pnlEtiquetas.ForeColor = Color.FromArgb(53, 53, 53);
            pnlEtiquetas.HeaderColor = Color.Transparent;
            pnlEtiquetas.Location = new Point(10, 87);
            pnlEtiquetas.Margin = new Padding(10);
            pnlEtiquetas.MinimumSize = new Size(136, 50);
            pnlEtiquetas.Name = "pnlEtiquetas";
            pnlEtiquetas.Padding = new Padding(20);
            pnlEtiquetas.Size = new Size(472, 201);
            pnlEtiquetas.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            pnlEtiquetas.TabIndex = 10;
            // 
            // contadorBox
            // 
            contadorBox.Alpha = 20;
            contadorBox.BackColor = Color.Transparent;
            contadorBox.Background = true;
            contadorBox.Background_WidthPen = 3F;
            contadorBox.BackgroundPen = true;
            contadorBox.ColorBackground = Color.White;
            contadorBox.ColorBackground_1 = Color.White;
            contadorBox.ColorBackground_2 = Color.White;
            contadorBox.ColorBackground_Pen = Color.White;
            contadorBox.ColorLighting = Color.White;
            contadorBox.ColorPen_1 = Color.White;
            contadorBox.ColorPen_2 = Color.White;
            contadorBox.Controls.Add(contadorDeEtiquetas);
            contadorBox.CyberGroupBoxStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            contadorBox.ForeColor = Color.Black;
            contadorBox.Lighting = false;
            contadorBox.LinearGradient_Background = false;
            contadorBox.LinearGradientPen = false;
            contadorBox.Location = new Point(216, 16);
            contadorBox.Name = "contadorBox";
            contadorBox.PenWidth = 15;
            contadorBox.RGB = false;
            contadorBox.Rounding = true;
            contadorBox.RoundingInt = 60;
            contadorBox.Size = new Size(45, 36);
            contadorBox.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            contadorBox.TabIndex = 93;
            contadorBox.Tag = "Cyber";
            contadorBox.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            contadorBox.Timer_RGB = 300;
            // 
            // contadorDeEtiquetas
            // 
            contadorDeEtiquetas.BackColor = Color.White;
            contadorDeEtiquetas.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            contadorDeEtiquetas.ForeColor = Color.Gray;
            contadorDeEtiquetas.Location = new Point(3, 6);
            contadorDeEtiquetas.Name = "contadorDeEtiquetas";
            contadorDeEtiquetas.Size = new Size(42, 24);
            contadorDeEtiquetas.TabIndex = 77;
            contadorDeEtiquetas.Text = "0";
            contadorDeEtiquetas.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textoEtiquetasNaoGeradas
            // 
            textoEtiquetasNaoGeradas.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textoEtiquetasNaoGeradas.ForeColor = Color.Gray;
            textoEtiquetasNaoGeradas.Location = new Point(144, 77);
            textoEtiquetasNaoGeradas.Name = "textoEtiquetasNaoGeradas";
            textoEtiquetasNaoGeradas.Size = new Size(187, 70);
            textoEtiquetasNaoGeradas.TabIndex = 19;
            textoEtiquetasNaoGeradas.Text = "Nenhuma etiqueta gerada. Informe a OS e quantidade de etiquetas desejada.";
            textoEtiquetasNaoGeradas.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // adicionarEtiquetaManualmente
            // 
            adicionarEtiquetaManualmente.Alpha = 20;
            adicionarEtiquetaManualmente.BackColor = Color.Transparent;
            adicionarEtiquetaManualmente.Background = true;
            adicionarEtiquetaManualmente.Background_WidthPen = 3F;
            adicionarEtiquetaManualmente.BackgroundPen = true;
            adicionarEtiquetaManualmente.ColorBackground = Color.White;
            adicionarEtiquetaManualmente.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            adicionarEtiquetaManualmente.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            adicionarEtiquetaManualmente.ColorBackground_Pen = Color.Silver;
            adicionarEtiquetaManualmente.ColorLighting = Color.FromArgb(29, 200, 238);
            adicionarEtiquetaManualmente.ColorPen_1 = Color.FromArgb(37, 52, 68);
            adicionarEtiquetaManualmente.ColorPen_2 = Color.FromArgb(41, 63, 86);
            adicionarEtiquetaManualmente.Controls.Add(numEtiquetas);
            adicionarEtiquetaManualmente.CyberGroupBoxStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            adicionarEtiquetaManualmente.ForeColor = Color.FromArgb(64, 64, 64);
            adicionarEtiquetaManualmente.Lighting = false;
            adicionarEtiquetaManualmente.LinearGradient_Background = false;
            adicionarEtiquetaManualmente.LinearGradientPen = false;
            adicionarEtiquetaManualmente.Location = new Point(384, 17);
            adicionarEtiquetaManualmente.Name = "adicionarEtiquetaManualmente";
            adicionarEtiquetaManualmente.PenWidth = 15;
            adicionarEtiquetaManualmente.RGB = false;
            adicionarEtiquetaManualmente.Rounding = true;
            adicionarEtiquetaManualmente.RoundingInt = 60;
            adicionarEtiquetaManualmente.Size = new Size(94, 45);
            adicionarEtiquetaManualmente.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            adicionarEtiquetaManualmente.TabIndex = 68;
            adicionarEtiquetaManualmente.Tag = "Cyber";
            adicionarEtiquetaManualmente.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            adicionarEtiquetaManualmente.Timer_RGB = 300;
            // 
            // numEtiquetas
            // 
            numEtiquetas.BackColor = Color.White;
            numEtiquetas.BaseColor = Color.White;
            numEtiquetas.ButtonColorA = Color.White;
            numEtiquetas.ButtonColorB = Color.Black;
            numEtiquetas.ButtonColorC = Color.Black;
            numEtiquetas.Enabled = false;
            numEtiquetas.Font = new Font("Segoe UI", 10F);
            numEtiquetas.ForeColor = Color.FromArgb(64, 64, 64);
            numEtiquetas.Location = new Point(13, 8);
            numEtiquetas.Maximum = 50L;
            numEtiquetas.Minimum = 0L;
            numEtiquetas.Name = "numEtiquetas";
            numEtiquetas.Size = new Size(67, 30);
            numEtiquetas.TabIndex = 16;
            numEtiquetas.Value = 0L;
            numEtiquetas.ValueChanged += GerarEtiquetas;
            // 
            // confirmar
            // 
            confirmar.BackColor = Color.White;
            confirmar.BorderColor = Color.FromArgb(64, 64, 64);
            confirmar.EnteredBorderColor = Color.FromArgb(23, 85, 71);
            confirmar.EnteredColor = Color.FromArgb(23, 85, 71);
            confirmar.Font = new Font("Microsoft Sans Serif", 12F);
            confirmar.Image = null;
            confirmar.ImageAlign = ContentAlignment.MiddleLeft;
            confirmar.InactiveColor = Color.FromArgb(29, 104, 91);
            confirmar.Location = new Point(245, 295);
            confirmar.Name = "confirmar";
            confirmar.PressedBorderColor = Color.FromArgb(23, 85, 71);
            confirmar.PressedColor = Color.FromArgb(23, 85, 71);
            confirmar.Size = new Size(237, 36);
            confirmar.TabIndex = 15;
            confirmar.Text = "CONFIRMAR  ✓";
            confirmar.TextAlignment = StringAlignment.Center;
            confirmar.Click += ConfirmarEnviodeEtiquetas;
            // 
            // RESET
            // 
            RESET.BackColor = Color.White;
            RESET.BorderColor = Color.Silver;
            RESET.EnteredBorderColor = Color.FromArgb(21, 35, 67);
            RESET.EnteredColor = Color.FromArgb(224, 224, 224);
            RESET.Font = new Font("Microsoft Sans Serif", 12F);
            RESET.Image = null;
            RESET.ImageAlign = ContentAlignment.MiddleLeft;
            RESET.InactiveColor = Color.White;
            RESET.Location = new Point(14, 296);
            RESET.Name = "RESET";
            RESET.PressedBorderColor = Color.FromArgb(21, 35, 67);
            RESET.PressedColor = Color.FromArgb(224, 224, 224);
            RESET.Size = new Size(221, 36);
            RESET.TabIndex = 16;
            RESET.Text = "RESET ↻";
            RESET.TextAlignment = StringAlignment.Center;
            RESET.Click += ResetButtonClick;
            // 
            // modoCaptura
            // 
            modoCaptura.BackColor = Color.FromArgb(238, 246, 250);
            modoCaptura.BackGColor = Color.FromArgb(238, 246, 250);
            modoCaptura.BaseColor = Color.FromArgb(251, 252, 253);
            modoCaptura.BorderColorG = Color.FromArgb(159, 159, 161);
            modoCaptura.BorderColorH = Color.Transparent;
            modoCaptura.Controls.Add(canalGroupBox);
            modoCaptura.Controls.Add(iniciarCaptura);
            modoCaptura.Controls.Add(prontoparainiciarcapturatext);
            modoCaptura.Controls.Add(textoModocaptura);
            modoCaptura.Controls.Add(pauseImagem);
            modoCaptura.Controls.Add(startImagem);
            modoCaptura.Enabled = false;
            modoCaptura.Font = new Font("Tahoma", 9F);
            modoCaptura.ForeColor = Color.FromArgb(53, 53, 53);
            modoCaptura.HeaderColor = Color.Transparent;
            modoCaptura.Location = new Point(6, 65);
            modoCaptura.MinimumSize = new Size(136, 50);
            modoCaptura.Name = "modoCaptura";
            modoCaptura.Padding = new Padding(5, 28, 5, 5);
            modoCaptura.Size = new Size(494, 350);
            modoCaptura.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            modoCaptura.TabIndex = 94;
            modoCaptura.Visible = false;
            // 
            // canalGroupBox
            // 
            canalGroupBox.BackColor = Color.FromArgb(221, 246, 248);
            canalGroupBox.BackGColor = Color.FromArgb(221, 246, 248);
            canalGroupBox.BaseColor = Color.FromArgb(238, 246, 250);
            canalGroupBox.BorderColorG = Color.FromArgb(159, 159, 161);
            canalGroupBox.BorderColorH = Color.Transparent;
            canalGroupBox.Controls.Add(canalTextbox);
            canalGroupBox.Enabled = false;
            canalGroupBox.Font = new Font("Tahoma", 9F);
            canalGroupBox.ForeColor = Color.FromArgb(65, 183, 205);
            canalGroupBox.HeaderColor = Color.Transparent;
            canalGroupBox.Location = new Point(143, 213);
            canalGroupBox.MinimumSize = new Size(136, 50);
            canalGroupBox.Name = "canalGroupBox";
            canalGroupBox.Padding = new Padding(5, 28, 5, 5);
            canalGroupBox.Size = new Size(208, 50);
            canalGroupBox.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            canalGroupBox.TabIndex = 103;
            canalGroupBox.Visible = false;
            // 
            // canalTextbox
            // 
            canalTextbox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            canalTextbox.ForeColor = Color.FromArgb(65, 183, 205);
            canalTextbox.Location = new Point(16, 15);
            canalTextbox.Name = "canalTextbox";
            canalTextbox.Size = new Size(183, 31);
            canalTextbox.TabIndex = 25;
            canalTextbox.Text = "CANAL  |  PARAMETRO";
            canalTextbox.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // iniciarCaptura
            // 
            iniciarCaptura.BackColor = Color.FromArgb(238, 246, 250);
            iniciarCaptura.BorderColor = Color.FromArgb(64, 64, 64);
            iniciarCaptura.EnteredBorderColor = Color.FromArgb(23, 85, 71);
            iniciarCaptura.EnteredColor = Color.FromArgb(23, 85, 71);
            iniciarCaptura.Font = new Font("Microsoft Sans Serif", 12F);
            iniciarCaptura.Image = null;
            iniciarCaptura.ImageAlign = ContentAlignment.MiddleLeft;
            iniciarCaptura.InactiveColor = Color.FromArgb(29, 104, 91);
            iniciarCaptura.Location = new Point(8, 293);
            iniciarCaptura.Name = "iniciarCaptura";
            iniciarCaptura.PressedBorderColor = Color.FromArgb(23, 85, 71);
            iniciarCaptura.PressedColor = Color.FromArgb(23, 85, 71);
            iniciarCaptura.Size = new Size(478, 36);
            iniciarCaptura.TabIndex = 23;
            iniciarCaptura.Text = "► Iniciar captura";
            iniciarCaptura.TextAlignment = StringAlignment.Center;
            iniciarCaptura.Click += iniciarCaptura_Click;
            // 
            // prontoparainiciarcapturatext
            // 
            prontoparainiciarcapturatext.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            prontoparainiciarcapturatext.ForeColor = Color.FromArgb(64, 64, 64);
            prontoparainiciarcapturatext.Location = new Point(109, 161);
            prontoparainiciarcapturatext.Name = "prontoparainiciarcapturatext";
            prontoparainiciarcapturatext.Size = new Size(284, 29);
            prontoparainiciarcapturatext.TabIndex = 20;
            prontoparainiciarcapturatext.Text = "Pronto para iniciar Captura!";
            prontoparainiciarcapturatext.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textoModocaptura
            // 
            textoModocaptura.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textoModocaptura.ForeColor = Color.Gray;
            textoModocaptura.Location = new Point(55, 184);
            textoModocaptura.Name = "textoModocaptura";
            textoModocaptura.Size = new Size(386, 31);
            textoModocaptura.TabIndex = 21;
            textoModocaptura.Text = "Leitura automática por canal de parametro";
            textoModocaptura.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pauseImagem
            // 
            pauseImagem.Image = (Image)resources.GetObject("pauseImagem.Image");
            pauseImagem.Location = new Point(221, 68);
            pauseImagem.Name = "pauseImagem";
            pauseImagem.Size = new Size(56, 65);
            pauseImagem.SizeMode = PictureBoxSizeMode.Zoom;
            pauseImagem.TabIndex = 105;
            pauseImagem.TabStop = false;
            pauseImagem.Visible = false;
            // 
            // startImagem
            // 
            startImagem.BackColor = Color.FromArgb(238, 246, 250);
            startImagem.Image = (Image)resources.GetObject("startImagem.Image");
            startImagem.Location = new Point(180, 39);
            startImagem.Name = "startImagem";
            startImagem.Size = new Size(134, 126);
            startImagem.SizeMode = PictureBoxSizeMode.Zoom;
            startImagem.TabIndex = 104;
            startImagem.TabStop = false;
            // 
            // maquinatexto
            // 
            maquinatexto.AutoSize = true;
            maquinatexto.BackColor = Color.Transparent;
            maquinatexto.Font = new Font("Tahoma", 9F);
            maquinatexto.ForeColor = Color.Gray;
            maquinatexto.Location = new Point(249, 20);
            maquinatexto.Name = "maquinatexto";
            maquinatexto.Size = new Size(61, 14);
            maquinatexto.TabIndex = 91;
            maquinatexto.Text = "MÁQUINA";
            // 
            // ostexto
            // 
            ostexto.AutoSize = true;
            ostexto.BackColor = Color.Transparent;
            ostexto.Font = new Font("Tahoma", 9F);
            ostexto.ForeColor = Color.Gray;
            ostexto.Location = new Point(29, 20);
            ostexto.Name = "ostexto";
            ostexto.Size = new Size(23, 14);
            ostexto.TabIndex = 90;
            ostexto.Text = "OS";
            // 
            // OS
            // 
            OS.BackColor = Color.White;
            OS.BorderColor = Color.Black;
            OS.EdgeColor = Color.White;
            OS.Font = new Font("Tahoma", 11F);
            OS.ForeColor = Color.Black;
            OS.Location = new Point(26, 37);
            OS.MaxLength = 6;
            OS.Multiline = false;
            OS.Name = "OS";
            OS.ReadOnly = false;
            OS.Size = new Size(203, 28);
            OS.TabIndex = 53;
            OS.TextAlignment = HorizontalAlignment.Center;
            OS.UseSystemPasswordChar = false;
            OS.Click += AutoSelecionarTodoTexto;
            OS.KeyPress += FormatarTextBox;
            // 
            // capturaviapopuptext
            // 
            capturaviapopuptext.AutoSize = true;
            capturaviapopuptext.BackColor = Color.White;
            capturaviapopuptext.Font = new Font("Tahoma", 13F);
            capturaviapopuptext.ForeColor = Color.Gray;
            capturaviapopuptext.Location = new Point(159, 42);
            capturaviapopuptext.Name = "capturaviapopuptext";
            capturaviapopuptext.Size = new Size(183, 22);
            capturaviapopuptext.TabIndex = 95;
            capturaviapopuptext.Text = "CAPTURA VIA POPUP";
            capturaviapopuptext.Visible = false;
            // 
            // dreamForm1
            // 
            dreamForm1.BackColor = Color.FromArgb(244, 247, 251);
            dreamForm1.ColorA = Color.FromArgb(244, 247, 251);
            dreamForm1.ColorB = Color.FromArgb(244, 247, 251);
            dreamForm1.ColorC = Color.FromArgb(244, 247, 251);
            dreamForm1.ColorD = Color.FromArgb(244, 247, 251);
            dreamForm1.ColorE = Color.FromArgb(244, 247, 251);
            dreamForm1.ColorF = Color.FromArgb(244, 247, 251);
            dreamForm1.Controls.Add(menuLateral);
            dreamForm1.Controls.Add(TopMenu);
            dreamForm1.Controls.Add(panel5);
            dreamForm1.Controls.Add(fardosText);
            dreamForm1.Controls.Add(label14);
            dreamForm1.Controls.Add(analiseMode);
            dreamForm1.Controls.Add(automaticselectedmode);
            dreamForm1.Dock = DockStyle.Fill;
            dreamForm1.Location = new Point(0, 0);
            dreamForm1.Name = "dreamForm1";
            dreamForm1.Size = new Size(1368, 720);
            dreamForm1.TabIndex = 1;
            dreamForm1.TabStop = false;
            dreamForm1.Text = "dreamForm1";
            dreamForm1.TitleAlign = HorizontalAlignment.Center;
            dreamForm1.TitleHeight = 25;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(244, 247, 251);
            panel5.Controls.Add(ss);
            panel5.Controls.Add(dadosFechamento);
            panel5.Controls.Add(TagsGroupBox);
            panel5.Controls.Add(finalizarGroupbox);
            panel5.Controls.Add(gestaoDados);
            panel5.Location = new Point(0, 97);
            panel5.Name = "panel5";
            panel5.Size = new Size(1369, 623);
            panel5.TabIndex = 97;
            // 
            // finalizarGroupbox
            // 
            finalizarGroupbox.BackColor = Color.Transparent;
            finalizarGroupbox.BackGColor = Color.White;
            finalizarGroupbox.BaseColor = Color.Transparent;
            finalizarGroupbox.BorderColorG = Color.Silver;
            finalizarGroupbox.BorderColorH = Color.Transparent;
            finalizarGroupbox.Controls.Add(Finish);
            finalizarGroupbox.Controls.Add(panel3);
            finalizarGroupbox.Controls.Add(label2);
            finalizarGroupbox.Controls.Add(label1);
            finalizarGroupbox.Font = new Font("Tahoma", 9F);
            finalizarGroupbox.ForeColor = Color.FromArgb(53, 53, 53);
            finalizarGroupbox.HeaderColor = Color.Transparent;
            finalizarGroupbox.Location = new Point(827, 515);
            finalizarGroupbox.MinimumSize = new Size(136, 50);
            finalizarGroupbox.Name = "finalizarGroupbox";
            finalizarGroupbox.Padding = new Padding(5, 28, 5, 5);
            finalizarGroupbox.Size = new Size(532, 102);
            finalizarGroupbox.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            finalizarGroupbox.TabIndex = 97;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 600000;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1368, 720);
            Controls.Add(dreamForm1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(1368, 720);
            MinimumSize = new Size(1368, 720);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "28";
            WindowState = FormWindowState.Maximized;
            TopMenu.ResumeLayout(false);
            TopMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            menuLateral.ResumeLayout(false);
            menuLateral.PerformLayout();
            automaticselectedmode.ResumeLayout(false);
            analiseMode.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ss.ResumeLayout(false);
            metriLabel.ResumeLayout(false);
            metriLabel.PerformLayout();
            gestaoDados.ResumeLayout(false);
            gestaoDados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)export).EndInit();
            ((System.ComponentModel.ISupportInitialize)button1).EndInit();
            ((System.ComponentModel.ISupportInitialize)importarDados).EndInit();
            dadosFechamento.ResumeLayout(false);
            dadosFechamento.PerformLayout();
            TagsGroupBox.ResumeLayout(false);
            TagsGroupBox.PerformLayout();
            manualTagGroup.ResumeLayout(false);
            manualTagGroup.PerformLayout();
            pnlEtiquetas.ResumeLayout(false);
            contadorBox.ResumeLayout(false);
            adicionarEtiquetaManualmente.ResumeLayout(false);
            modoCaptura.ResumeLayout(false);
            canalGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pauseImagem).EndInit();
            ((System.ComponentModel.ISupportInitialize)startImagem).EndInit();
            dreamForm1.ResumeLayout(false);
            dreamForm1.PerformLayout();
            panel5.ResumeLayout(false);
            finalizarGroupbox.ResumeLayout(false);
            finalizarGroupbox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label37;
        private PictureBox pictureBox2;
        private PictureBox pictureBox4;
        private Label label56;
        private ReaLTaiizor.Controls.AirButton btnGerarArquivo;
        private ReaLTaiizor.Controls.GroupBox ss;
        public ReaLTaiizor.Controls.DungeonTextBox OS;
        public ReaLTaiizor.Controls.Button confirmar;
        public ReaLTaiizor.Controls.GroupBox pnlEtiquetas;
        public ReaLTaiizor.Controls.GroupBox manualTagGroup;
        public ReaLTaiizor.Controls.ForeverNumeric numEtiquetas;
        public ReaLTaiizor.Controls.Button Finish;
        public ReaLTaiizor.Controls.Button RESET;
        public ReaLTaiizor.Controls.CheckBox saveauto;
        public ReaLTaiizor.Controls.GroupBox gestaoDados;
        public ReaLTaiizor.Controls.GroupBox dadosFechamento;
        private PictureBox button1;
        private Label label12;
        public ReaLTaiizor.Controls.Button autoInsert;
        private Label label18;
        public Label textoEtiquetasNaoGeradas;
        private ReaLTaiizor.Controls.CyberGroupBox adicionarEtiquetaManualmente;
        public ReaLTaiizor.Controls.GroupBox TagsGroupBox;
        private Label label26;
        private Label label16;
        private PictureBox importarDados;
        private Label label17;
        private Label label19;
        private Label label20;
        private PictureBox export;
        private Label label31;
        private Label label32;
        public ReaLTaiizor.Controls.AloneComboBox selectmaq;
        public ReaLTaiizor.Controls.DungeonTextBox DATA;
        private Label label46;
        public ReaLTaiizor.Controls.DungeonTextBox hourBox;
        public GroupBox metriLabel;
        private Label label10;
        private Label label8;
        private Label label29;
        private Label label5;
        private Label label4;
        private Label unfDefinidatext;
        private Label unfDuplicate;
        public TextBox uiMin;
        public TextBox uiMax;
        private Label lenDefinidatext;
        private Label lenDuplicate;
        public TextBox uhmlMin;
        public TextBox uhmlMax;
        private Label areaDefinidatext;
        private Label areaDuplicate;
        public TextBox areaMin;
        public TextBox areaMax;
        private Label micDefinidatext;
        private Label micDuplicate;
        public TextBox micMin;
        public TextBox micMax;
        private Label bDefinidatext;
        private Label bDuplicate;
        public TextBox bMin;
        public TextBox bMax;
        private Label rdDefinidatext;
        private Label rdDuplicate;
        public TextBox rdMin;
        public TextBox rdMax;
        private Label strDefinidatext;
        private Label strDuplicate;
        public TextBox strMin;
        public TextBox strMax;
        private Label UNF;
        private Label label9;
        private Label label13;
        private Label label7;
        private Label RD;
        private Label label21;
        private Panel barra_horizontal2;
        private Panel barra_horizontal3;
        private Panel barra_horizontal4;
        private Panel barra_horizontal5;
        private Panel barra_horizontal6;
        private Panel barra_horizontal7;
        private ReaLTaiizor.Controls.CyberGroupBox contadorBox;
        private Label label14;
        public ReaLTaiizor.Controls.Button selecManual;
        public ReaLTaiizor.Controls.Button selecAutomatica;
        private ReaLTaiizor.Controls.GroupBox analiseMode;
        public ReaLTaiizor.Controls.Button porEtiq;
        public ReaLTaiizor.Controls.Button porParam;
        public Label prontoparainiciarcapturatext;
        public ReaLTaiizor.Controls.Button iniciarCaptura;
        public Label textoModocaptura;
        public Label contadorDeEtiquetas;
        public ReaLTaiizor.Controls.Button button4;
        public ReaLTaiizor.Controls.Button button5;
        public ReaLTaiizor.Controls.Button button3;
        public ReaLTaiizor.Controls.Button button2;
        private Panel panel1;
        private Panel panel2;
        private Label label2;
        private Panel panel3;
        private Label label1;
        public Label canalTextbox;
        private ReaLTaiizor.Controls.ForeverMinimize foreverMinimize1;
        private ReaLTaiizor.Controls.ForeverMaximize foreverMaximize1;
        public ReaLTaiizor.Controls.Button fardosText;
        private ReaLTaiizor.Controls.ForeverClose foreverClose2;
        private Label versaoForm;
        private Label MakeCottonName;
        private ReaLTaiizor.Forms.DreamForm dreamForm1;
        private Panel panel5;
        private Label label11;
        private Label label15;
        private PictureBox pictureBox1;
        private PictureBox startImagem;
        private PictureBox pauseImagem;
        public ReaLTaiizor.Controls.Button restartApplicationButton;
        private System.Windows.Forms.Timer timer1;
        private Panel panel7;
        private Label label22;
        private Panel panel8;
        public ReaLTaiizor.Controls.Button relatorios;
        public ReaLTaiizor.Controls.GroupBox automaticselectedmode;
        public ReaLTaiizor.Controls.GroupBox canalGroupBox;
        public Label ostexto;
        public Label maquinatexto;
        public Label capturaviapopuptext;
        public ReaLTaiizor.Controls.GroupBox modoCaptura;
        public ReaLTaiizor.Controls.GroupBox finalizarGroupbox;
        private PictureBox pictureBox3;
        public Label roleUsuario;
        public Label nomeUsuario;
        public ReaLTaiizor.Controls.GroupBox menuLateral;
        public ReaLTaiizor.Controls.Button menuLateralButton;
        public Label label3;
        private ReaLTaiizor.Controls.AloneComboBox selecionarVelocidadedeParametro;
        private CheckBox exibirNotificacoes;
        private CheckBox exibirFardosAnalisados;
        private Panel panel4;
    }
}
