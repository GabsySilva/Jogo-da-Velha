namespace Jogo_da_Velha
{
    partial class frmJogovelha
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblJg = new System.Windows.Forms.Label();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.lblPlacar = new System.Windows.Forms.Label();
            this.lblJogX = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblX = new System.Windows.Forms.Label();
            this.lblEmpate = new System.Windows.Forms.Label();
            this.lblO = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblJg
            // 
            this.lblJg.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblJg.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJg.ForeColor = System.Drawing.SystemColors.Control;
            this.lblJg.Location = new System.Drawing.Point(-1, 0);
            this.lblJg.Name = "lblJg";
            this.lblJg.Size = new System.Drawing.Size(485, 61);
            this.lblJg.TabIndex = 0;
            this.lblJg.Text = "Jogo da velha";
            this.lblJg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(117, 92);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(85, 86);
            this.btn1.TabIndex = 1;
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btn2
            // 
            this.btn2.Location = new System.Drawing.Point(201, 92);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(85, 86);
            this.btn2.TabIndex = 2;
            this.btn2.UseVisualStyleBackColor = true;
            // 
            // btn3
            // 
            this.btn3.Location = new System.Drawing.Point(285, 92);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(85, 86);
            this.btn3.TabIndex = 3;
            this.btn3.UseVisualStyleBackColor = true;
            // 
            // btn4
            // 
            this.btn4.Location = new System.Drawing.Point(117, 177);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(85, 86);
            this.btn4.TabIndex = 4;
            this.btn4.UseVisualStyleBackColor = true;
            // 
            // btn5
            // 
            this.btn5.Location = new System.Drawing.Point(201, 177);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(85, 86);
            this.btn5.TabIndex = 5;
            this.btn5.UseVisualStyleBackColor = true;
            // 
            // btn6
            // 
            this.btn6.Location = new System.Drawing.Point(285, 177);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(85, 86);
            this.btn6.TabIndex = 6;
            this.btn6.UseVisualStyleBackColor = true;
            // 
            // btn7
            // 
            this.btn7.Location = new System.Drawing.Point(117, 262);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(85, 86);
            this.btn7.TabIndex = 7;
            this.btn7.UseVisualStyleBackColor = true;
            // 
            // btn8
            // 
            this.btn8.Location = new System.Drawing.Point(201, 262);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(85, 86);
            this.btn8.TabIndex = 8;
            this.btn8.UseVisualStyleBackColor = true;
            // 
            // btn9
            // 
            this.btn9.Location = new System.Drawing.Point(285, 262);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(85, 86);
            this.btn9.TabIndex = 9;
            this.btn9.UseVisualStyleBackColor = true;
            // 
            // lblPlacar
            // 
            this.lblPlacar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblPlacar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlacar.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPlacar.Location = new System.Drawing.Point(-4, 377);
            this.lblPlacar.Name = "lblPlacar";
            this.lblPlacar.Size = new System.Drawing.Size(488, 52);
            this.lblPlacar.TabIndex = 10;
            this.lblPlacar.Text = "Placar";
            this.lblPlacar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblJogX
            // 
            this.lblJogX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJogX.Location = new System.Drawing.Point(2, 429);
            this.lblJogX.Name = "lblJogX";
            this.lblJogX.Size = new System.Drawing.Size(119, 30);
            this.lblJogX.TabIndex = 11;
            this.lblJogX.Text = "Jog X";
            this.lblJogX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(184, 429);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 30);
            this.label1.TabIndex = 12;
            this.label1.Text = "Empate";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(365, 429);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 30);
            this.label2.TabIndex = 13;
            this.label2.Text = "Jog O";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblX
            // 
            this.lblX.AutoSize = true;
            this.lblX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblX.Location = new System.Drawing.Point(53, 463);
            this.lblX.Name = "lblX";
            this.lblX.Size = new System.Drawing.Size(18, 20);
            this.lblX.TabIndex = 14;
            this.lblX.Text = "0";
            this.lblX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEmpate
            // 
            this.lblEmpate.AutoSize = true;
            this.lblEmpate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpate.Location = new System.Drawing.Point(237, 463);
            this.lblEmpate.Name = "lblEmpate";
            this.lblEmpate.Size = new System.Drawing.Size(18, 20);
            this.lblEmpate.TabIndex = 15;
            this.lblEmpate.Text = "0";
            this.lblEmpate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblO
            // 
            this.lblO.AutoSize = true;
            this.lblO.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblO.Location = new System.Drawing.Point(416, 463);
            this.lblO.Name = "lblO";
            this.lblO.Size = new System.Drawing.Size(18, 20);
            this.lblO.TabIndex = 16;
            this.lblO.Text = "0";
            this.lblO.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmJogovelha
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 498);
            this.Controls.Add(this.lblO);
            this.Controls.Add(this.lblEmpate);
            this.Controls.Add(this.lblX);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblJogX);
            this.Controls.Add(this.lblPlacar);
            this.Controls.Add(this.btn9);
            this.Controls.Add(this.btn8);
            this.Controls.Add(this.btn7);
            this.Controls.Add(this.btn6);
            this.Controls.Add(this.btn5);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.lblJg);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmJogovelha";
            this.Text = "Jogo da velha";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblJg;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Label lblPlacar;
        private System.Windows.Forms.Label lblJogX;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblX;
        private System.Windows.Forms.Label lblEmpate;
        private System.Windows.Forms.Label lblO;
    }
}

