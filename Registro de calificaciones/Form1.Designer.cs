namespace Registro_de_calificaciones
{
    partial class Form1 
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblNota1;
        private System.Windows.Forms.Label lblNota2;
        private System.Windows.Forms.Label lblNota3;
        private System.Windows.Forms.Label lblPromedio;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblResumen;

        private System.Windows.Forms.TextBox txtMatricula;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtNota1;
        private System.Windows.Forms.TextBox txtNota2;
        private System.Windows.Forms.TextBox txtNota3;

        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnResumen;
        private System.Windows.Forms.Button btnSalir;

        private System.Windows.Forms.ErrorProvider errorProvider1;

        private System.Windows.Forms.GroupBox grpEstudiante;
        private System.Windows.Forms.GroupBox grpNotas;
        private System.Windows.Forms.GroupBox grpResultados;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            lblTitulo = new System.Windows.Forms.Label();

            grpEstudiante = new System.Windows.Forms.GroupBox();
            lblMatricula = new System.Windows.Forms.Label();
            txtMatricula = new System.Windows.Forms.TextBox();
            lblNombre = new System.Windows.Forms.Label();
            txtNombre = new System.Windows.Forms.TextBox();

            grpNotas = new System.Windows.Forms.GroupBox();
            lblNota1 = new System.Windows.Forms.Label();
            txtNota1 = new System.Windows.Forms.TextBox();
            lblNota2 = new System.Windows.Forms.Label();
            txtNota2 = new System.Windows.Forms.TextBox();
            lblNota3 = new System.Windows.Forms.Label();
            txtNota3 = new System.Windows.Forms.TextBox();

            grpResultados = new System.Windows.Forms.GroupBox();
            lblPromedio = new System.Windows.Forms.Label();
            lblEstado = new System.Windows.Forms.Label();
            lblResumen = new System.Windows.Forms.Label();

            btnRegistrar = new System.Windows.Forms.Button();
            btnNuevo = new System.Windows.Forms.Button();
            btnResumen = new System.Windows.Forms.Button();
            btnSalir = new System.Windows.Forms.Button();

            errorProvider1 = new System.Windows.Forms.ErrorProvider(components);

            grpEstudiante.SuspendLayout();
            grpNotas.SuspendLayout();
            grpResultados.SuspendLayout();
            SuspendLayout();

            // FORMULARIO

            Text = "Registro de Calificaciones";
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ClientSize = new System.Drawing.Size(680, 480);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // TITULO

            lblTitulo.Text = "REGISTRO DE CALIFICACIONES";
            lblTitulo.Font = new System.Drawing.Font(
                "Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new System.Drawing.Point(130, 20);

            // DATOS DEL ESTUDIANTE

            grpEstudiante.Text = "Datos del estudiante";
            grpEstudiante.Location = new System.Drawing.Point(25, 75);
            grpEstudiante.Size = new System.Drawing.Size(620, 110);

            lblMatricula.Text = "Matrícula:";
            lblMatricula.Location = new System.Drawing.Point(20, 32);
            lblMatricula.AutoSize = true;

            txtMatricula.Name = "txtMatricula";
            txtMatricula.Location = new System.Drawing.Point(105, 28);
            txtMatricula.Size = new System.Drawing.Size(180, 25);

            lblNombre.Text = "Nombre:";
            lblNombre.Location = new System.Drawing.Point(20, 70);
            lblNombre.AutoSize = true;

            txtNombre.Name = "txtNombre";
            txtNombre.Location = new System.Drawing.Point(105, 66);
            txtNombre.Size = new System.Drawing.Size(460, 25);

            grpEstudiante.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    lblMatricula, txtMatricula,
                    lblNombre, txtNombre
                });

            // CALIFICACIONES

            grpNotas.Text = "Calificaciones (0 - 100)";
            grpNotas.Location = new System.Drawing.Point(25, 200);
            grpNotas.Size = new System.Drawing.Size(620, 90);

            lblNota1.Text = "Nota 1:";
            lblNota1.Location = new System.Drawing.Point(20, 38);
            lblNota1.AutoSize = true;

            txtNota1.Name = "txtNota1";
            txtNota1.Location = new System.Drawing.Point(75, 34);
            txtNota1.Size = new System.Drawing.Size(100, 25);

            lblNota2.Text = "Nota 2:";
            lblNota2.Location = new System.Drawing.Point(205, 38);
            lblNota2.AutoSize = true;

            txtNota2.Name = "txtNota2";
            txtNota2.Location = new System.Drawing.Point(260, 34);
            txtNota2.Size = new System.Drawing.Size(100, 25);

            lblNota3.Text = "Nota 3:";
            lblNota3.Location = new System.Drawing.Point(390, 38);
            lblNota3.AutoSize = true;

            txtNota3.Name = "txtNota3";
            txtNota3.Location = new System.Drawing.Point(445, 34);
            txtNota3.Size = new System.Drawing.Size(100, 25);

            grpNotas.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    lblNota1, txtNota1,
                    lblNota2, txtNota2,
                    lblNota3, txtNota3
                });

            // RESULTADOS

            grpResultados.Text = "Resultados";
            grpResultados.Location = new System.Drawing.Point(25, 305);
            grpResultados.Size = new System.Drawing.Size(620, 90);

            lblPromedio.Text = "Promedio:";
            lblPromedio.Location = new System.Drawing.Point(20, 28);
            lblPromedio.AutoSize = true;
            lblPromedio.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            lblEstado.Text = "Estado:";
            lblEstado.Location = new System.Drawing.Point(300, 28);
            lblEstado.AutoSize = true;
            lblEstado.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            lblResumen.Text = "Aún no hay registros.";
            lblResumen.Location = new System.Drawing.Point(20, 62);
            lblResumen.AutoSize = true;

            grpResultados.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    lblPromedio, lblEstado, lblResumen
                });

            // BOTONES

            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Text = "Registrar";
            btnRegistrar.Location = new System.Drawing.Point(25, 415);
            btnRegistrar.Size = new System.Drawing.Size(130, 38);

            btnNuevo.Name = "btnNuevo";
            btnNuevo.Text = "Nuevo";
            btnNuevo.Location = new System.Drawing.Point(175, 415);
            btnNuevo.Size = new System.Drawing.Size(130, 38);

            btnResumen.Name = "btnResumen";
            btnResumen.Text = "Resumen";
            btnResumen.Location = new System.Drawing.Point(325, 415);
            btnResumen.Size = new System.Drawing.Size(130, 38);

            btnSalir.Name = "btnSalir";
            btnSalir.Text = "Salir";
            btnSalir.Location = new System.Drawing.Point(515, 415);
            btnSalir.Size = new System.Drawing.Size(130, 38);

            // ERROR PROVIDER

            errorProvider1.ContainerControl = this;

            // AGREGAR CONTROLES

            Controls.Add(lblTitulo);
            Controls.Add(grpEstudiante);
            Controls.Add(grpNotas);
            Controls.Add(grpResultados);

            Controls.Add(btnRegistrar);
            Controls.Add(btnNuevo);
            Controls.Add(btnResumen);
            Controls.Add(btnSalir);

            grpEstudiante.ResumeLayout(false);
            grpEstudiante.PerformLayout();

            grpNotas.ResumeLayout(false);
            grpNotas.PerformLayout();

            grpResultados.ResumeLayout(false);
            grpResultados.PerformLayout();

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
