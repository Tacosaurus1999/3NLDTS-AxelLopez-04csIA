using System;
using System.IO;
using System.Windows.Forms;

namespace _3NLIDTS_AxelLopez_04csIA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Puedes agregar aquí cualquier lógica de inicialización si es necesaria.
        }

        // Método para limpiar todos los campos del formulario
        private void LimpiarCampos()
        {
            tbNombre.Clear();
            tbApellido.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            rbMujer.Checked = false;
            rbHombre.Checked = false;
        }

        // Evento del botón para borrar los valores
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // Evento del botón para guardar los valores
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1. Validar que los campos obligatorios no estén vacíos.
            if (string.IsNullOrWhiteSpace(tbNombre.Text) ||
                string.IsNullOrWhiteSpace(tbApellido.Text) ||
                string.IsNullOrWhiteSpace(tbEdad.Text))
            {
                MessageBox.Show("Por favor, complete los campos de Nombre, Apellidos y Edad.",
                                "Campos Incompletos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // 2. Validar que la edad y la estatura sean valores numéricos.
            int edad;
            double estatura;

            if (!int.TryParse(tbEdad.Text, out edad))
            {
                MessageBox.Show("El valor de la edad no es un número válido.",
                                "Error de Formato",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            if (!double.TryParse(tbEstatura.Text, out estatura))
            {
                MessageBox.Show("El valor de la estatura no es un número válido.",
                                "Error de Formato",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            // 3. Determinar el género seleccionado.
            string genero = "No especificado";
            if (rbHombre.Checked)
            {
                genero = "Hombre";
            }
            else if (rbMujer.Checked)
            {
                genero = "Femenino";
            }

            // 4. Crear la cadena de texto con los datos a guardar.
            string datos = $"{tbNombre.Text.Trim()},{tbApellido.Text.Trim()},{edad},{estatura},{tbTelefono.Text.Trim()},{genero}";

            // 5. Guardar los datos en un archivo de texto.
            try
            {
                // La ruta del archivo se guarda en la misma carpeta del ejecutable.
                string rutaArchivo = "DatosUsuarios.txt";
                File.AppendAllText(rutaArchivo, datos + Environment.NewLine);

                MessageBox.Show("Datos guardados con éxito en el archivo DatosUsuarios.txt",
                                "Registro Exitoso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                // 6. Limpiar los campos después de guardar.
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al guardar los datos: {ex.Message}",
                                "Error de Archivo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}