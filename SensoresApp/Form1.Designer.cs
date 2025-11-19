namespace SensoresApp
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
            txtJson = new TextBox();
            btnBuscarJson = new Button();
            chkCsv = new CheckBox();
            chkXml = new CheckBox();
            txtCsv = new TextBox();
            btnCsv = new Button();
            btnXml = new Button();
            txtXml = new TextBox();
            btnResumen = new Button();
            txtResumen = new TextBox();
            btnProcesar = new Button();
            txtResultado = new TextBox();
            SuspendLayout();
            // 
            // txtJson
            // 
            txtJson.Location = new Point(24, 27);
            txtJson.Name = "txtJson";
            txtJson.Size = new Size(380, 23);
            txtJson.TabIndex = 0;
            // 
            // btnBuscarJson
            // 
            btnBuscarJson.Location = new Point(433, 27);
            btnBuscarJson.Name = "btnBuscarJson";
            btnBuscarJson.Size = new Size(199, 23);
            btnBuscarJson.TabIndex = 1;
            btnBuscarJson.Text = "Seleccionar Json Origen";
            btnBuscarJson.UseVisualStyleBackColor = true;
            btnBuscarJson.Click += btnBuscarJson_Click;
            // 
            // chkCsv
            // 
            chkCsv.AutoSize = true;
            chkCsv.Location = new Point(24, 82);
            chkCsv.Name = "chkCsv";
            chkCsv.Size = new Size(47, 19);
            chkCsv.TabIndex = 2;
            chkCsv.Text = "CSV";
            chkCsv.UseVisualStyleBackColor = true;
            chkCsv.CheckedChanged += chkCsv_CheckedChanged;
            // 
            // chkXml
            // 
            chkXml.AutoSize = true;
            chkXml.Location = new Point(24, 174);
            chkXml.Name = "chkXml";
            chkXml.Size = new Size(50, 19);
            chkXml.TabIndex = 3;
            chkXml.Text = "XML";
            chkXml.UseVisualStyleBackColor = true;
            chkXml.CheckedChanged += chkXml_CheckedChanged;
            // 
            // txtCsv
            // 
            txtCsv.Location = new Point(24, 107);
            txtCsv.Name = "txtCsv";
            txtCsv.Size = new Size(380, 23);
            txtCsv.TabIndex = 4;
            // 
            // btnCsv
            // 
            btnCsv.Location = new Point(433, 107);
            btnCsv.Name = "btnCsv";
            btnCsv.Size = new Size(199, 23);
            btnCsv.TabIndex = 5;
            btnCsv.Text = "Seleccionar Destino CSV";
            btnCsv.UseVisualStyleBackColor = true;
            btnCsv.Click += btnCsv_Click;
            // 
            // btnXml
            // 
            btnXml.Location = new Point(433, 198);
            btnXml.Name = "btnXml";
            btnXml.Size = new Size(199, 23);
            btnXml.TabIndex = 7;
            btnXml.Text = "Seleccionar Destino XML";
            btnXml.UseVisualStyleBackColor = true;
            btnXml.Click += btnXml_Click;
            // 
            // txtXml
            // 
            txtXml.Location = new Point(24, 199);
            txtXml.Name = "txtXml";
            txtXml.Size = new Size(380, 23);
            txtXml.TabIndex = 6;
            // 
            // btnResumen
            // 
            btnResumen.Location = new Point(433, 267);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(199, 23);
            btnResumen.TabIndex = 9;
            btnResumen.Text = "Seleccionar Destino Json Resumen";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // txtResumen
            // 
            txtResumen.Location = new Point(24, 267);
            txtResumen.Name = "txtResumen";
            txtResumen.Size = new Size(380, 23);
            txtResumen.TabIndex = 8;
            // 
            // btnProcesar
            // 
            btnProcesar.Location = new Point(433, 325);
            btnProcesar.Name = "btnProcesar";
            btnProcesar.Size = new Size(199, 23);
            btnProcesar.TabIndex = 10;
            btnProcesar.Text = "Procesar";
            btnProcesar.UseVisualStyleBackColor = true;
            btnProcesar.Click += btnProcesar_Click;
            // 
            // txtResultado
            // 
            txtResultado.Location = new Point(24, 370);
            txtResultado.Multiline = true;
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(608, 174);
            txtResultado.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(676, 583);
            Controls.Add(txtResultado);
            Controls.Add(btnProcesar);
            Controls.Add(btnResumen);
            Controls.Add(txtResumen);
            Controls.Add(btnXml);
            Controls.Add(txtXml);
            Controls.Add(btnCsv);
            Controls.Add(txtCsv);
            Controls.Add(chkXml);
            Controls.Add(chkCsv);
            Controls.Add(btnBuscarJson);
            Controls.Add(txtJson);
            Name = "Form1";
            Text = "Sensores APP";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtJson;
        private Button btnBuscarJson;
        private CheckBox chkCsv;
        private CheckBox chkXml;
        private TextBox txtCsv;
        private Button btnCsv;
        private Button btnXml;
        private TextBox txtXml;
        private Button btnResumen;
        private TextBox txtResumen;
        private Button btnProcesar;
        private TextBox txtResultado;
    }
}
