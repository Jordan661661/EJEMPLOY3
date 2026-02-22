namespace EJEMPLOY3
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
            tabControlMain = new TabControl();
            tabSecuencial = new TabPage();
            txtSecCalif = new TextBox();
            label4 = new Label();
            txtSecCarrera = new TextBox();
            label3 = new Label();
            txtSecNombre = new TextBox();
            label2 = new Label();
            txtSecMat = new TextBox();
            label1 = new Label();
            btnSecAdd = new Button();
            btnSecShow = new Button();
            lstSecOutput = new ListBox();
            tabIndexado = new TabPage();
            txtIdxCalif = new TextBox();
            label9 = new Label();
            txtIdxCarrera = new TextBox();
            label8 = new Label();
            txtIdxNombre = new TextBox();
            label7 = new Label();
            txtIdxMat = new TextBox();
            label6 = new Label();
            btnIdxInsert = new Button();
            txtIdxSearchMat = new TextBox();
            btnIdxSearch = new Button();
            btnIdxShowAll = new Button();
            lstIdxOutput = new ListBox();
            tabDirecto = new TabPage();
            txtHashMonto = new TextBox();
            label13 = new Label();
            txtHashMat = new TextBox();
            label12 = new Label();
            btnHashInsert = new Button();
            txtHashSearchMat = new TextBox();
            btnHashConsult = new Button();
            lstHashOutput = new ListBox();
            tabControlMain.SuspendLayout();
            tabSecuencial.SuspendLayout();
            tabIndexado.SuspendLayout();
            tabDirecto.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlMain
            // 
            tabControlMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControlMain.Controls.Add(tabSecuencial);
            tabControlMain.Controls.Add(tabIndexado);
            tabControlMain.Controls.Add(tabDirecto);
            tabControlMain.Location = new Point(12, 12);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(776, 426);
            tabControlMain.TabIndex = 0;
            // 
            // tabSecuencial
            // 
            tabSecuencial.Controls.Add(txtSecCalif);
            tabSecuencial.Controls.Add(label4);
            tabSecuencial.Controls.Add(txtSecCarrera);
            tabSecuencial.Controls.Add(label3);
            tabSecuencial.Controls.Add(txtSecNombre);
            tabSecuencial.Controls.Add(label2);
            tabSecuencial.Controls.Add(txtSecMat);
            tabSecuencial.Controls.Add(label1);
            tabSecuencial.Controls.Add(btnSecAdd);
            tabSecuencial.Controls.Add(btnSecShow);
            tabSecuencial.Controls.Add(lstSecOutput);
            tabSecuencial.Location = new Point(4, 29);
            tabSecuencial.Name = "tabSecuencial";
            tabSecuencial.Padding = new Padding(10);
            tabSecuencial.Size = new Size(768, 393);
            tabSecuencial.TabIndex = 0;
            tabSecuencial.Text = "Secuencial (.txt)";
            // 
            // txtSecCalif
            // 
            txtSecCalif.Location = new Point(100, 100);
            txtSecCalif.Name = "txtSecCalif";
            txtSecCalif.Size = new Size(200, 27);
            txtSecCalif.TabIndex = 0;
            // 
            // label4
            // 
            label4.Location = new Point(10, 100);
            label4.Name = "label4";
            label4.Size = new Size(80, 23);
            label4.TabIndex = 1;
            label4.Text = "Calificación:";
            // 
            // txtSecCarrera
            // 
            txtSecCarrera.Location = new Point(100, 70);
            txtSecCarrera.Name = "txtSecCarrera";
            txtSecCarrera.Size = new Size(200, 27);
            txtSecCarrera.TabIndex = 2;
            // 
            // label3
            // 
            label3.Location = new Point(10, 70);
            label3.Name = "label3";
            label3.Size = new Size(80, 23);
            label3.TabIndex = 3;
            label3.Text = "Carrera:";
            // 
            // txtSecNombre
            // 
            txtSecNombre.Location = new Point(100, 40);
            txtSecNombre.Name = "txtSecNombre";
            txtSecNombre.Size = new Size(200, 27);
            txtSecNombre.TabIndex = 4;
            // 
            // label2
            // 
            label2.Location = new Point(10, 40);
            label2.Name = "label2";
            label2.Size = new Size(80, 23);
            label2.TabIndex = 5;
            label2.Text = "Nombre:";
            // 
            // txtSecMat
            // 
            txtSecMat.Location = new Point(100, 10);
            txtSecMat.Name = "txtSecMat";
            txtSecMat.Size = new Size(200, 27);
            txtSecMat.TabIndex = 6;
            // 
            // label1
            // 
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(80, 23);
            label1.TabIndex = 7;
            label1.Text = "Matrícula:";
            // 
            // btnSecAdd
            // 
            btnSecAdd.Location = new Point(320, 10);
            btnSecAdd.Name = "btnSecAdd";
            btnSecAdd.Size = new Size(120, 30);
            btnSecAdd.TabIndex = 8;
            btnSecAdd.Text = "Agregar registro";
            btnSecAdd.Click += btnSecAdd_Click;
            // 
            // btnSecShow
            // 
            btnSecShow.Location = new Point(320, 50);
            btnSecShow.Name = "btnSecShow";
            btnSecShow.Size = new Size(120, 30);
            btnSecShow.TabIndex = 9;
            btnSecShow.Text = "Mostrar todos";
            btnSecShow.Click += btnSecShow_Click;
            // 
            // lstSecOutput
            // 
            lstSecOutput.Location = new Point(10, 140);
            lstSecOutput.Name = "lstSecOutput";
            lstSecOutput.Size = new Size(740, 244);
            lstSecOutput.TabIndex = 10;
            // 
            // tabIndexado
            // 
            tabIndexado.Controls.Add(txtIdxCalif);
            tabIndexado.Controls.Add(label9);
            tabIndexado.Controls.Add(txtIdxCarrera);
            tabIndexado.Controls.Add(label8);
            tabIndexado.Controls.Add(txtIdxNombre);
            tabIndexado.Controls.Add(label7);
            tabIndexado.Controls.Add(txtIdxMat);
            tabIndexado.Controls.Add(label6);
            tabIndexado.Controls.Add(btnIdxInsert);
            tabIndexado.Controls.Add(txtIdxSearchMat);
            tabIndexado.Controls.Add(btnIdxSearch);
            tabIndexado.Controls.Add(btnIdxShowAll);
            tabIndexado.Controls.Add(lstIdxOutput);
            tabIndexado.Location = new Point(4, 29);
            tabIndexado.Name = "tabIndexado";
            tabIndexado.Size = new Size(768, 393);
            tabIndexado.TabIndex = 1;
            tabIndexado.Text = "Indexado (estudiantes.dat)";
            // 
            // txtIdxCalif
            // 
            txtIdxCalif.Location = new Point(100, 100);
            txtIdxCalif.Name = "txtIdxCalif";
            txtIdxCalif.Size = new Size(200, 27);
            txtIdxCalif.TabIndex = 0;
            // 
            // label9
            // 
            label9.Location = new Point(10, 100);
            label9.Name = "label9";
            label9.Size = new Size(80, 23);
            label9.TabIndex = 1;
            label9.Text = "Calificación:";
            // 
            // txtIdxCarrera
            // 
            txtIdxCarrera.Location = new Point(100, 70);
            txtIdxCarrera.Name = "txtIdxCarrera";
            txtIdxCarrera.Size = new Size(200, 27);
            txtIdxCarrera.TabIndex = 2;
            // 
            // label8
            // 
            label8.Location = new Point(10, 70);
            label8.Name = "label8";
            label8.Size = new Size(80, 23);
            label8.TabIndex = 3;
            label8.Text = "Carrera:";
            // 
            // txtIdxNombre
            // 
            txtIdxNombre.Location = new Point(100, 40);
            txtIdxNombre.Name = "txtIdxNombre";
            txtIdxNombre.Size = new Size(200, 27);
            txtIdxNombre.TabIndex = 4;
            // 
            // label7
            // 
            label7.Location = new Point(10, 40);
            label7.Name = "label7";
            label7.Size = new Size(80, 23);
            label7.TabIndex = 5;
            label7.Text = "Nombre:";
            // 
            // txtIdxMat
            // 
            txtIdxMat.Location = new Point(100, 10);
            txtIdxMat.Name = "txtIdxMat";
            txtIdxMat.Size = new Size(200, 27);
            txtIdxMat.TabIndex = 6;
            // 
            // label6
            // 
            label6.Location = new Point(10, 10);
            label6.Name = "label6";
            label6.Size = new Size(80, 23);
            label6.TabIndex = 7;
            label6.Text = "Matrícula:";
            // 
            // btnIdxInsert
            // 
            btnIdxInsert.Location = new Point(320, 10);
            btnIdxInsert.Name = "btnIdxInsert";
            btnIdxInsert.Size = new Size(120, 30);
            btnIdxInsert.TabIndex = 8;
            btnIdxInsert.Text = "Insertar estudiante";
            btnIdxInsert.Click += btnIdxInsert_Click;
            // 
            // txtIdxSearchMat
            // 
            txtIdxSearchMat.Location = new Point(494, 100);
            txtIdxSearchMat.Name = "txtIdxSearchMat";
            txtIdxSearchMat.Size = new Size(120, 27);
            txtIdxSearchMat.TabIndex = 9;
            // 
            // btnIdxSearch
            // 
            btnIdxSearch.Location = new Point(320, 100);
            btnIdxSearch.Name = "btnIdxSearch";
            btnIdxSearch.Size = new Size(168, 25);
            btnIdxSearch.TabIndex = 10;
            btnIdxSearch.Text = "Buscar por matrícula";
            btnIdxSearch.Click += btnIdxSearch_Click;
            // 
            // btnIdxShowAll
            // 
            btnIdxShowAll.Location = new Point(320, 55);
            btnIdxShowAll.Name = "btnIdxShowAll";
            btnIdxShowAll.Size = new Size(120, 30);
            btnIdxShowAll.TabIndex = 11;
            btnIdxShowAll.Text = "Mostrar todos";
            btnIdxShowAll.Click += btnIdxShowAll_Click;
            // 
            // lstIdxOutput
            // 
            lstIdxOutput.Location = new Point(10, 140);
            lstIdxOutput.Name = "lstIdxOutput";
            lstIdxOutput.Size = new Size(740, 244);
            lstIdxOutput.TabIndex = 12;
            // 
            // tabDirecto
            // 
            tabDirecto.Controls.Add(txtHashMonto);
            tabDirecto.Controls.Add(label13);
            tabDirecto.Controls.Add(txtHashMat);
            tabDirecto.Controls.Add(label12);
            tabDirecto.Controls.Add(btnHashInsert);
            tabDirecto.Controls.Add(txtHashSearchMat);
            tabDirecto.Controls.Add(btnHashConsult);
            tabDirecto.Controls.Add(lstHashOutput);
            tabDirecto.Location = new Point(4, 29);
            tabDirecto.Name = "tabDirecto";
            tabDirecto.Size = new Size(768, 393);
            tabDirecto.TabIndex = 2;
            tabDirecto.Text = "Directo (Hash pagos)";
            // 
            // txtHashMonto
            // 
            txtHashMonto.Location = new Point(100, 40);
            txtHashMonto.Name = "txtHashMonto";
            txtHashMonto.Size = new Size(200, 27);
            txtHashMonto.TabIndex = 0;
            // 
            // label13
            // 
            label13.Location = new Point(10, 40);
            label13.Name = "label13";
            label13.Size = new Size(80, 23);
            label13.TabIndex = 1;
            label13.Text = "Monto:";
            // 
            // txtHashMat
            // 
            txtHashMat.Location = new Point(100, 10);
            txtHashMat.Name = "txtHashMat";
            txtHashMat.Size = new Size(200, 27);
            txtHashMat.TabIndex = 2;
            // 
            // label12
            // 
            label12.Location = new Point(10, 10);
            label12.Name = "label12";
            label12.Size = new Size(80, 23);
            label12.TabIndex = 3;
            label12.Text = "Matrícula:";
            // 
            // btnHashInsert
            // 
            btnHashInsert.Location = new Point(320, 10);
            btnHashInsert.Name = "btnHashInsert";
            btnHashInsert.Size = new Size(120, 30);
            btnHashInsert.TabIndex = 4;
            btnHashInsert.Text = "Registrar pago";
            btnHashInsert.Click += btnHashInsert_Click;
            // 
            // txtHashSearchMat
            // 
            txtHashSearchMat.Location = new Point(547, 46);
            txtHashSearchMat.Name = "txtHashSearchMat";
            txtHashSearchMat.Size = new Size(120, 27);
            txtHashSearchMat.TabIndex = 5;
            // 
            // btnHashConsult
            // 
            btnHashConsult.Location = new Point(320, 46);
            btnHashConsult.Name = "btnHashConsult";
            btnHashConsult.Size = new Size(221, 25);
            btnHashConsult.TabIndex = 6;
            btnHashConsult.Text = "Consultar pago por matricula";
            btnHashConsult.Click += btnHashConsult_Click;
            // 
            // lstHashOutput
            // 
            lstHashOutput.Location = new Point(10, 90);
            lstHashOutput.Name = "lstHashOutput";
            lstHashOutput.Size = new Size(740, 284);
            lstHashOutput.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControlMain);
            Name = "Form1";
            Text = "Sistema de Control Escolar";
            tabControlMain.ResumeLayout(false);
            tabSecuencial.ResumeLayout(false);
            tabSecuencial.PerformLayout();
            tabIndexado.ResumeLayout(false);
            tabIndexado.PerformLayout();
            tabDirecto.ResumeLayout(false);
            tabDirecto.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabSecuencial;
        private System.Windows.Forms.TabPage tabIndexado;
        private System.Windows.Forms.TabPage tabDirecto;

        // Secuencial controls
        private System.Windows.Forms.TextBox txtSecCalif;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSecCarrera;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSecNombre;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSecMat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSecAdd;
        private System.Windows.Forms.Button btnSecShow;
        private System.Windows.Forms.ListBox lstSecOutput;

        // Indexado controls
        private System.Windows.Forms.TextBox txtIdxCalif;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtIdxCarrera;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtIdxNombre;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtIdxMat;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnIdxInsert;
        private System.Windows.Forms.TextBox txtIdxSearchMat;
        private System.Windows.Forms.Button btnIdxSearch;
        private System.Windows.Forms.Button btnIdxShowAll;
        private System.Windows.Forms.ListBox lstIdxOutput;

        // Directo (Hash) controls
        private System.Windows.Forms.TextBox txtHashMonto;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtHashMat;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnHashInsert;
        private System.Windows.Forms.TextBox txtHashSearchMat;
        private System.Windows.Forms.Button btnHashConsult;
        private System.Windows.Forms.ListBox lstHashOutput;

        #endregion
    }
}
