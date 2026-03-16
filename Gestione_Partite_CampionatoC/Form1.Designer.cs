namespace Gestione_Partite_CampionatoC
{
    partial class Form1
    {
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
            numGoalOspiti = new NumericUpDown();
            numGoalCasa = new NumericUpDown();
            txtSquadraOspiti = new TextBox();
            txtSquadraCasa = new TextBox();
            lblCasa = new Label();
            lblOspiti = new Label();
            label1 = new Label();
            label2 = new Label();
            lstPartite = new ListBox();
            btnAdd = new Button();
            btnSalva = new Button();
            txtOutput = new TextBox();
            btnStatistiche = new Button();
            txtCerca = new TextBox();
            btnCerca = new Button();
            lblCerca = new Label();
            btnMostraTutto = new Button();
            ((System.ComponentModel.ISupportInitialize)numGoalOspiti).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGoalCasa).BeginInit();
            SuspendLayout();
            // 
            // numGoalOspiti
            // 
            numGoalOspiti.Location = new Point(929, 154);
            numGoalOspiti.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numGoalOspiti.Name = "numGoalOspiti";
            numGoalOspiti.Size = new Size(168, 39);
            numGoalOspiti.TabIndex = 0;
            // 
            // numGoalCasa
            // 
            numGoalCasa.Location = new Point(929, 54);
            numGoalCasa.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numGoalCasa.Name = "numGoalCasa";
            numGoalCasa.Size = new Size(162, 39);
            numGoalCasa.TabIndex = 1;
            // 
            // txtSquadraOspiti
            // 
            txtSquadraOspiti.Location = new Point(317, 154);
            txtSquadraOspiti.Name = "txtSquadraOspiti";
            txtSquadraOspiti.Size = new Size(200, 39);
            txtSquadraOspiti.TabIndex = 3;
            // 
            // txtSquadraCasa
            // 
            txtSquadraCasa.Location = new Point(317, 54);
            txtSquadraCasa.Name = "txtSquadraCasa";
            txtSquadraCasa.Size = new Size(200, 39);
            txtSquadraCasa.TabIndex = 4;
            // 
            // lblCasa
            // 
            lblCasa.AutoSize = true;
            lblCasa.Location = new Point(104, 57);
            lblCasa.Name = "lblCasa";
            lblCasa.Size = new Size(189, 32);
            lblCasa.TabIndex = 5;
            lblCasa.Text = "Squadra di Casa:";
            // 
            // lblOspiti
            // 
            lblOspiti.AutoSize = true;
            lblOspiti.Location = new Point(58, 157);
            lblOspiti.Name = "lblOspiti";
            lblOspiti.Size = new Size(235, 32);
            lblOspiti.TabIndex = 6;
            lblOspiti.Text = "Squadra degli Ospiti:";
            // 
            // label1
            // 
            label1.Location = new Point(656, 35);
            label1.Name = "label1";
            label1.Size = new Size(226, 70);
            label1.TabIndex = 7;
            label1.Text = "Goal della squadra di Casa:";
            // 
            // label2
            // 
            label2.Location = new Point(656, 140);
            label2.Name = "label2";
            label2.Size = new Size(236, 66);
            label2.TabIndex = 8;
            label2.Text = "Goal della squadra di Casa:";
            // 
            // lstPartite
            // 
            lstPartite.FormattingEnabled = true;
            lstPartite.Location = new Point(58, 272);
            lstPartite.Name = "lstPartite";
            lstPartite.Size = new Size(786, 356);
            lstPartite.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(1235, 76);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(204, 84);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Aggiungi Partita";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(1285, 904);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(186, 66);
            btnSalva.TabIndex = 11;
            btnSalva.Text = "Salva";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += btnSalva_Click;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(58, 694);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.Size = new Size(438, 276);
            txtOutput.TabIndex = 12;
            // 
            // btnStatistiche
            // 
            btnStatistiche.Location = new Point(1193, 262);
            btnStatistiche.Name = "btnStatistiche";
            btnStatistiche.Size = new Size(246, 106);
            btnStatistiche.TabIndex = 13;
            btnStatistiche.Text = "Mostra statistiche campionato";
            btnStatistiche.UseVisualStyleBackColor = true;
            btnStatistiche.Click += btnStatistiche_Click;
            // 
            // txtCerca
            // 
            txtCerca.Location = new Point(1157, 487);
            txtCerca.Name = "txtCerca";
            txtCerca.Size = new Size(200, 39);
            txtCerca.TabIndex = 14;
            // 
            // btnCerca
            // 
            btnCerca.Location = new Point(1377, 478);
            btnCerca.Name = "btnCerca";
            btnCerca.Size = new Size(164, 56);
            btnCerca.TabIndex = 15;
            btnCerca.Text = "Cerca";
            btnCerca.UseVisualStyleBackColor = true;
            btnCerca.Click += btnCerca_Click;
            // 
            // lblCerca
            // 
            lblCerca.Location = new Point(875, 467);
            lblCerca.Name = "lblCerca";
            lblCerca.Size = new Size(250, 117);
            lblCerca.TabIndex = 16;
            lblCerca.Text = "Inserisci il nome della squadra da cercare";
            // 
            // btnMostraTutto
            // 
            btnMostraTutto.Location = new Point(1205, 600);
            btnMostraTutto.Name = "btnMostraTutto";
            btnMostraTutto.Size = new Size(194, 56);
            btnMostraTutto.TabIndex = 17;
            btnMostraTutto.Text = "Mostra Tutto";
            btnMostraTutto.UseVisualStyleBackColor = true;
            btnMostraTutto.Click += btnMostraTutto_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1576, 1046);
            Controls.Add(btnMostraTutto);
            Controls.Add(lblCerca);
            Controls.Add(btnCerca);
            Controls.Add(txtCerca);
            Controls.Add(btnStatistiche);
            Controls.Add(txtOutput);
            Controls.Add(btnSalva);
            Controls.Add(btnAdd);
            Controls.Add(lstPartite);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblOspiti);
            Controls.Add(lblCasa);
            Controls.Add(txtSquadraCasa);
            Controls.Add(txtSquadraOspiti);
            Controls.Add(numGoalCasa);
            Controls.Add(numGoalOspiti);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numGoalOspiti).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGoalCasa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numGoalOspiti;
        private NumericUpDown numGoalCasa;
        private TextBox txtSquadraOspiti;
        private TextBox txtSquadraCasa;
        private Label lblCasa;
        private Label lblOspiti;
        private Label label1;
        private Label label2;
        private ListBox lstPartite;
        private Button btnAdd;
        private Button btnSalva;
        private TextBox txtOutput;
        private Button btnStatistiche;
        private TextBox txtCerca;
        private Button btnCerca;
        private Label lblCerca;
        private Button btnMostraTutto;
    }
}
