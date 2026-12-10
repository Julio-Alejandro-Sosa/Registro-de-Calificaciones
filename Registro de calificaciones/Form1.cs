using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Registro_de_calificaciones
{
    public partial class Form1 : Form
    {
        private int estudiantes = 0;
        private int aprobados = 0;
        private int reprobados = 0;

        private decimal sumaPromedios = 0;
        private decimal promedioMayor = 0;

        public Form1()
        {
            InitializeComponent();

            btnRegistrar.Click += btnRegistrar_Click;
            btnNuevo.Click += btnNuevo_Click;
            btnResumen.Click += btnResumen_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private bool ValidarCampos()
        {
            bool valido = true;
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                errorProvider1.SetError(
                    txtMatricula, "La matrícula está vacía.");
                valido = false;
            }

            string nombre = txtNombre.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre) ||
                !Regex.IsMatch(nombre, @"^[\p{L}\s]+$"))
            {
                errorProvider1.SetError(
                    txtNombre,
                    "Ingrese un nombre válido, sin números ni símbolos.");
                valido = false;
            }

            TextBox[] notas =
            {
                txtNota1, txtNota2, txtNota3
            };

            foreach (TextBox campo in notas)
            {
                if (!decimal.TryParse(
                    campo.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal nota) ||
                    nota < 0 || nota > 100)
                {
                    errorProvider1.SetError(
                        campo,
                        "Ingrese un número entre 0 y 100.");
                    valido = false;
                }
            }

            return valido;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                MessageBox.Show(
                    "Hay campos inválidos. Verifique los datos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            decimal nota1 = decimal.Parse(
                txtNota1.Text, CultureInfo.CurrentCulture);

            decimal nota2 = decimal.Parse(
                txtNota2.Text, CultureInfo.CurrentCulture);

            decimal nota3 = decimal.Parse(
                txtNota3.Text, CultureInfo.CurrentCulture);

            decimal promedio = (nota1 + nota2 + nota3) / 3m;

            lblPromedio.Text = $"Promedio: {promedio:F2}";

            if (promedio >= 70)
            {
                lblEstado.Text = "Estado: Aprobado";
                aprobados++;
            }
            else
            {
                lblEstado.Text = "Estado: Reprobado";
                reprobados++;

                MessageBox.Show(
                    "El estudiante tiene un promedio menor de 70.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            estudiantes++;
            sumaPromedios += promedio;

            if (estudiantes == 1 || promedio > promedioMayor)
            {
                promedioMayor = promedio;
            }

            lblResumen.Text =
                $"Aprobados: {aprobados}  " +
                $"Reprobados: {reprobados}  " +
                $"Promedio del curso: {sumaPromedios / estudiantes:F2}  " +
                $"Mayor: {promedioMayor:F2}";

            btnRegistrar.Enabled = false;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();

            lblPromedio.Text = "Promedio:";
            lblEstado.Text = "Estado:";

            errorProvider1.Clear();

            btnRegistrar.Enabled = true;
            txtMatricula.Focus();
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (estudiantes == 0)
            {
                MessageBox.Show(
                    "No hay estudiantes registrados.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            decimal promedioCurso = sumaPromedios / estudiantes;

            string mensaje =
                $"Estudiantes registrados: {estudiantes}\n" +
                $"Aprobados: {aprobados}\n" +
                $"Reprobados: {reprobados}\n" +
                $"Promedio del curso: {promedioCurso:F2}\n" +
                $"Promedio mayor: {promedioMayor:F2}";

            MessageBox.Show(
                mensaje,
                "Resumen del curso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
