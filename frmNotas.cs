using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Registrodecalificaciones
{
    public partial class frmNotas : Form
    {
        private int aprobados = 0;
        private int reprobados = 0;

        private List<decimal> promedios = new List<decimal>();
        private HashSet<string> matriculas = new HashSet<string>();

        public frmNotas()
        {
            InitializeComponent();

            btnRegistrar.Click += btnRegistrar_Click;
            btnNuevo.Click += btnNuevo_Click;
            btnResumen.Click += btnResumen_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            bool valido = true;

            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                errorProvider1.SetError(txtMatricula, "Ingrese la matrícula");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "Ingrese el nombre");
                valido = false;
            }
            else if (!EsNombreValido(txtNombre.Text.Trim()))
            {
                errorProvider1.SetError(txtNombre, "El nombre no debe contener números ni símbolos");
                valido = false;
            }

            decimal nota1, nota2, nota3;

            bool nota1Valida = ValidarNota(txtNota1, out nota1);
            bool nota2Valida = ValidarNota(txtNota2, out nota2);
            bool nota3Valida = ValidarNota(txtNota3, out nota3);

            if (!nota1Valida || !nota2Valida || !nota3Valida)
                valido = false;

            if (!valido)
            {
                MessageBox.Show(
                    "Hay campos inválidos. Verifique los datos ingresados.",
                    "Error de validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            string matricula = txtMatricula.Text.Trim();

            if (matriculas.Contains(matricula))
            {
                errorProvider1.SetError(txtMatricula,
                    "Esta matrícula ya fue registrada");
                MessageBox.Show(
                    "Esta matrícula ya fue registrada.",
                    "Error de validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            decimal promedio = (nota1 + nota2 + nota3) / 3;

            matriculas.Add(matricula);
            promedios.Add(promedio);

            if (promedio >= 70)
                aprobados++;
            else
                reprobados++;

            lblPromedio.Text = "Promedio: " + promedio.ToString("0.00");
            lblEstado.Text = "Estado: " + (promedio >= 70 ? "Aprobado" : "Reprobado");
            lblEstado.ForeColor = promedio >= 70
                ? Color.FromArgb(21, 128, 61)
                : Color.FromArgb(185, 28, 28);
            lblAprobados.Text = "Aprobados: " + aprobados;
            lblReprobados.Text = "Reprobados: " + reprobados;

            decimal promedioCurso = 0;

            foreach (decimal p in promedios)
                promedioCurso += p;

            promedioCurso /= promedios.Count;

            lblPromediodelcurso.Text =
                "Promedio del curso: " + promedioCurso.ToString("0.00");

            lblMayor.Text =
                "Promedio mayor: " + MaximoPromedio().ToString("0.00");

            btnRegistrar.Enabled = false;
            btnRegistrar.BackColor = Color.FromArgb(148, 163, 184);

            if (promedio < 70)
            {
                MessageBox.Show(
                    "Estudiante registrado con promedio menor de 70 (Reprobado).\nPromedio: " +
                    promedio.ToString("0.00"),
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            else
            {
                MessageBox.Show(
                    "Estudiante registrado correctamente (Aprobado).\nPromedio: " +
                    promedio.ToString("0.00"),
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private bool EsNombreValido(string nombre)
        {
            foreach (char c in nombre)
            {
                if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                    return false;
            }

            return true;
        }

        private bool ValidarNota(TextBox txtNota, out decimal nota)
        {
            if (!decimal.TryParse(txtNota.Text.Trim(), out nota) || nota < 0 || nota > 100)
            {
                errorProvider1.SetError(txtNota, "Ingrese un número entre 0 y 100");
                return false;
            }

            return true;
        }

        private decimal MaximoPromedio()
        {
            decimal mayor = promedios[0];

            foreach (decimal p in promedios)
            {
                if (p > mayor)
                    mayor = p;
            }

            return mayor;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();

            errorProvider1.Clear();

            lblPromedio.Text = "Promedio: --";
            lblEstado.Text = "Estado: --";
            lblEstado.ForeColor = Color.FromArgb(71, 85, 105);
            btnRegistrar.Enabled = true;
            btnRegistrar.BackColor = Color.FromArgb(37, 99, 235);
            txtMatricula.Focus();
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (promedios.Count == 0)
            {
                MessageBox.Show(
                    "Todavía no hay estudiantes registrados.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            MessageBox.Show(
                "RESUMEN DEL CURSO\n\n" +
                "Estudiantes registrados: " + promedios.Count +
                "\nAprobados: " + aprobados +
                "\nReprobados: " + reprobados +
                "\n" + lblPromediodelcurso.Text +
                "\n" + lblMayor.Text,
                "Resumen",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea salir del programa?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
                Application.Exit();
        }

        private void btnResumen_Click_1(object sender, EventArgs e)
        {

        }
    }
}