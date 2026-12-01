namespace ServidorGourmet
{
    partial class UCBitacora
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvBitacora = new DataGridView();
            label1 = new Label();
            ActualizarBitacora = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBitacora).BeginInit();
            SuspendLayout();
            // 
            // dgvBitacora
            // 
            dgvBitacora.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBitacora.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBitacora.BackgroundColor = Color.FromArgb(245, 247, 250);
            dgvBitacora.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBitacora.Location = new Point(3, 303);
            dgvBitacora.Name = "dgvBitacora";
            dgvBitacora.ReadOnly = true;
            dgvBitacora.RowHeadersWidth = 72;
            dgvBitacora.Size = new Size(1040, 917);
            dgvBitacora.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 20.1428585F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(392, 49);
            label1.Name = "label1";
            label1.Size = new Size(191, 59);
            label1.TabIndex = 1;
            label1.Text = "Bitácora";
            // 
            // ActualizarBitacora
            // 
            ActualizarBitacora.BackColor = Color.DeepSkyBlue;
            ActualizarBitacora.FlatAppearance.BorderSize = 0;
            ActualizarBitacora.FlatStyle = FlatStyle.Flat;
            ActualizarBitacora.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ActualizarBitacora.Location = new Point(411, 166);
            ActualizarBitacora.Name = "ActualizarBitacora";
            ActualizarBitacora.Size = new Size(154, 54);
            ActualizarBitacora.TabIndex = 2;
            ActualizarBitacora.Text = "Actualizar";
            ActualizarBitacora.UseVisualStyleBackColor = false;
            ActualizarBitacora.Click += ActualizarBitacora_Click;
            // 
            // UCBitacora
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(ActualizarBitacora);
            Controls.Add(label1);
            Controls.Add(dgvBitacora);
            Name = "UCBitacora";
            Size = new Size(1046, 1236);
            Load += UCBitacora_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBitacora).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvBitacora;
        private Label label1;
        private Button ActualizarBitacora;
    }
}
