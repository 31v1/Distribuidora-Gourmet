namespace CapaPresentacion
{
    partial class FormRegistroIngrediente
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            Id = new Label();
            Nombre = new Label();
            UnidadMedida = new Label();
            ExistenciaActual = new Label();
            CostoUnitario = new Label();
            txtIdIngrediente = new TextBox();
            txtNombreIngrediente = new TextBox();
            txtUnidadMedida = new TextBox();
            txtExistencia = new TextBox();
            txtCosto = new TextBox();
            btnLimpiarRegistro = new Button();
            btnRegistrarRegistro = new Button();
            btnRegresarRegistro = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(288, 55);
            label1.Name = "label1";
            label1.Size = new Size(547, 74);
            label1.TabIndex = 0;
            label1.Text = "Registrar Ingrediente";
            // 
            // Id
            // 
            Id.AutoSize = true;
            Id.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Id.Location = new Point(94, 188);
            Id.Name = "Id";
            Id.Size = new Size(79, 65);
            Id.TabIndex = 1;
            Id.Text = "Id:";
            // 
            // Nombre
            // 
            Nombre.AutoSize = true;
            Nombre.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Nombre.Location = new Point(94, 348);
            Nombre.Name = "Nombre";
            Nombre.Size = new Size(213, 65);
            Nombre.TabIndex = 2;
            Nombre.Text = "Nombre:";
            // 
            // UnidadMedida
            // 
            UnidadMedida.AutoSize = true;
            UnidadMedida.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UnidadMedida.Location = new Point(94, 516);
            UnidadMedida.Name = "UnidadMedida";
            UnidadMedida.Size = new Size(427, 65);
            UnidadMedida.TabIndex = 3;
            UnidadMedida.Text = "Unidad de medida:";
            // 
            // ExistenciaActual
            // 
            ExistenciaActual.AutoSize = true;
            ExistenciaActual.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ExistenciaActual.Location = new Point(94, 661);
            ExistenciaActual.Name = "ExistenciaActual";
            ExistenciaActual.Size = new Size(380, 65);
            ExistenciaActual.TabIndex = 4;
            ExistenciaActual.Text = "Existencia actual:";
            ExistenciaActual.Click += label2_Click;
            // 
            // CostoUnitario
            // 
            CostoUnitario.AutoSize = true;
            CostoUnitario.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CostoUnitario.Location = new Point(94, 833);
            CostoUnitario.Name = "CostoUnitario";
            CostoUnitario.Size = new Size(342, 65);
            CostoUnitario.TabIndex = 5;
            CostoUnitario.Text = "Costo Unitario:";
            // 
            // txtIdIngrediente
            // 
            txtIdIngrediente.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtIdIngrediente.Location = new Point(527, 188);
            txtIdIngrediente.Name = "txtIdIngrediente";
            txtIdIngrediente.Size = new Size(449, 70);
            txtIdIngrediente.TabIndex = 6;
            // 
            // txtNombreIngrediente
            // 
            txtNombreIngrediente.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombreIngrediente.Location = new Point(528, 343);
            txtNombreIngrediente.Name = "txtNombreIngrediente";
            txtNombreIngrediente.Size = new Size(448, 70);
            txtNombreIngrediente.TabIndex = 7;
            // 
            // txtUnidadMedida
            // 
            txtUnidadMedida.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUnidadMedida.Location = new Point(527, 511);
            txtUnidadMedida.Name = "txtUnidadMedida";
            txtUnidadMedida.Size = new Size(449, 70);
            txtUnidadMedida.TabIndex = 8;
            // 
            // txtExistencia
            // 
            txtExistencia.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtExistencia.Location = new Point(528, 656);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(448, 70);
            txtExistencia.TabIndex = 9;
            // 
            // txtCosto
            // 
            txtCosto.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCosto.Location = new Point(528, 828);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(448, 70);
            txtCosto.TabIndex = 10;
            // 
            // btnLimpiarRegistro
            // 
            btnLimpiarRegistro.BackColor = Color.White;
            btnLimpiarRegistro.Font = new Font("Segoe UI", 20.1428585F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiarRegistro.ForeColor = SystemColors.MenuHighlight;
            btnLimpiarRegistro.Location = new Point(174, 975);
            btnLimpiarRegistro.Name = "btnLimpiarRegistro";
            btnLimpiarRegistro.Size = new Size(200, 79);
            btnLimpiarRegistro.TabIndex = 11;
            btnLimpiarRegistro.Text = "Limpiar";
            btnLimpiarRegistro.UseVisualStyleBackColor = false;
            btnLimpiarRegistro.Click += btnLimpiarRegistro_Click;
            // 
            // btnRegistrarRegistro
            // 
            btnRegistrarRegistro.BackColor = SystemColors.ButtonHighlight;
            btnRegistrarRegistro.Font = new Font("Segoe UI", 20F);
            btnRegistrarRegistro.ForeColor = Color.Blue;
            btnRegistrarRegistro.Location = new Point(464, 975);
            btnRegistrarRegistro.Name = "btnRegistrarRegistro";
            btnRegistrarRegistro.Size = new Size(240, 79);
            btnRegistrarRegistro.TabIndex = 12;
            btnRegistrarRegistro.Text = "Registrar";
            btnRegistrarRegistro.UseVisualStyleBackColor = false;
            btnRegistrarRegistro.Click += btnRegistrarRegistro_Click;
            // 
            // btnRegresarRegistro
            // 
            btnRegresarRegistro.Font = new Font("Segoe UI", 20F);
            btnRegresarRegistro.ForeColor = Color.Red;
            btnRegresarRegistro.Location = new Point(779, 975);
            btnRegresarRegistro.Name = "btnRegresarRegistro";
            btnRegresarRegistro.Size = new Size(249, 79);
            btnRegresarRegistro.TabIndex = 13;
            btnRegresarRegistro.Text = "Regresar";
            btnRegresarRegistro.UseVisualStyleBackColor = true;
            btnRegresarRegistro.Click += btnRegresarRegistro_Click;
            // 
            // FormRegistroIngrediente
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1222, 1093);
            Controls.Add(btnRegresarRegistro);
            Controls.Add(btnRegistrarRegistro);
            Controls.Add(btnLimpiarRegistro);
            Controls.Add(txtCosto);
            Controls.Add(txtExistencia);
            Controls.Add(txtUnidadMedida);
            Controls.Add(txtNombreIngrediente);
            Controls.Add(txtIdIngrediente);
            Controls.Add(CostoUnitario);
            Controls.Add(ExistenciaActual);
            Controls.Add(UnidadMedida);
            Controls.Add(Nombre);
            Controls.Add(Id);
            Controls.Add(label1);
            Name = "FormRegistroIngrediente";
            Text = "FormRegistroIngrediente";
            Load += FormRegistroIngrediente_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label Id;
        private Label Nombre;
        private Label UnidadMedida;
        private Label ExistenciaActual;
        private Label CostoUnitario;
        private TextBox txtIdIngrediente;
        private TextBox txtNombreIngrediente;
        private TextBox txtUnidadMedida;
        private TextBox txtExistencia;
        private TextBox txtCosto;
        private Button btnLimpiarRegistro;
        private Button btnRegistrarRegistro;
        private Button btnRegresarRegistro;
    }
}