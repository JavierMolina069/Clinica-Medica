using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Windows.Forms;
using System.Drawing.Printing;
using Clínica_Médica;
using Microsoft.Win32;

namespace ClinicaMedica
{
    public partial class MainForm : Form
    {
        private List<Ficha> historialFichas = new List<Ficha>();
        private int contadorFichas = 0;
        private DateTime horaUltimaFicha;
        private int minutosPorPaciente = 10;
        private int fichaContador = 0;

        private int GenerarNumeroFicha()
        {
            return fichaContador++;
        }


        public MainForm()
        {
            InitializeComponent();

            // Asociar evento de impresión
            printDocumentFicha.PrintPage += printDocumentFicha_PrintPage;
            printPreviewDialogFichaa.Document = printDocumentFicha;

            cmbEspecialidad.Items.AddRange(new string[] { "Medicina General", "Pediatría", "Odontología", "Ginecología" });
            cmbEspecialidad.SelectedIndex = 0;
            btnRegistrarFicha.Enabled = true;

            timerFicha.Interval = 10000; // 10 segundo
            timerFicha.Tick += TimerFicha_Tick;
        }

        private void TimerFicha_Tick(object sender, EventArgs e)
        {
            if ((DateTime.Now - horaUltimaFicha).TotalSeconds >= 10)
            {
                btnRegistrarFicha.Enabled = true;
                timerFicha.Stop();
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtEdad.Clear();
            txtSintomas.Clear();
            txtTratamiento.Clear();
            txtDoctor.Clear();
            cmbEspecialidad.SelectedIndex = 0;
        }

        private void ActualizarHistorial()
        {
            dgvHistorial.DataSource = null;
            dgvHistorial.DataSource = historialFichas;
        }

        private void btnGuardarHistorial_Click(object sender, EventArgs e)
        {
            string fechaArchivo = DateTime.Now.ToString("yyyyMMdd");
            string ruta = $"Historial_{fechaArchivo}.txt";

            using (StreamWriter sw = new StreamWriter(ruta))
            {
                foreach (var ficha in historialFichas)
                {
                    sw.WriteLine($"Ficha: {ficha.NumeroFicha}");
                    sw.WriteLine($"Nombre: {ficha.NombrePaciente}");
                    sw.WriteLine($"Edad: {ficha.Edad}");
                    sw.WriteLine($"Prioridad: {ficha.Prioridad}");
                    sw.WriteLine($"Especialidad: {ficha.Especialidad}");
                    sw.WriteLine($"Síntomas: {ficha.Sintomas}");
                    sw.WriteLine($"Tratamiento: {ficha.Tratamiento}");
                    sw.WriteLine($"Doctor: {ficha.Doctor}");
                    sw.WriteLine($"Hora estimada de atención: {ficha.HoraEstimadaAtencion:hh:mm tt}");
                    sw.WriteLine($"Fecha de registro: {ficha.FechaHoraRegistro:dd/MM/yyyy}");
                    sw.WriteLine("-----------------------------------------");
                }
            }

            MessageBox.Show("Historial guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void printDocumentFicha_PrintPage(object sender, PrintPageEventArgs e)
        {
        }

        // Método para registrar una nueva ficha
        private void btnRegistrarFicha_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtEdad.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre y la edad del paciente.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtEdad.Text, out int edad))
            {
                MessageBox.Show("Edad inválida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            contadorFichas++;
            string numeroFicha = "F" + contadorFichas.ToString("D3");

            DateTime horaAtencion = DateTime.Now;
            if (historialFichas.Count > 0)
            {
                horaAtencion = historialFichas.Last().HoraEstimadaAtencion.AddMinutes(minutosPorPaciente);
            }

            string prioridad = (edad < 5 || edad > 65) ? "Alta" : "Normal";

            string especialidad = cmbEspecialidad.SelectedItem?.ToString() ?? "No asignada";

            // Verificar si la especialidad es Ginecología o Odontología y mostrar mensaje
            if (especialidad == "Ginecología" || especialidad == "Odontología")
            {
                MessageBox.Show($"Especialidad seleccionada: {especialidad}", "Verificación Especialidad", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            Ficha nuevaFicha = new Ficha
            {
                NumeroFicha = numeroFicha,
                NombrePaciente = txtNombre.Text.Trim(),
                Edad = edad,
                Prioridad = prioridad,
                Especialidad = especialidad,
                Sintomas = txtSintomas.Text.Trim(),
                Tratamiento = txtTratamiento.Text.Trim(),
                Doctor = txtDoctor.Text.Trim(),
                FechaHoraRegistro = DateTime.Now,
                HoraEstimadaAtencion = horaAtencion
            };

            historialFichas.Add(nuevaFicha);

            // Ordenar las fichas por prioridad y fecha
            historialFichas = historialFichas
                .OrderByDescending(f => f.Prioridad == "Alta")
                .ThenBy(f => f.FechaHoraRegistro)
                .ToList();

            ActualizarHistorial();

            lblContadorFichas.Text = "Fichas del día: " + contadorFichas.ToString();

            // Mostrar número de ficha registrado
            MessageBox.Show($"Ficha registrada: {numeroFicha}\nNombre: {nuevaFicha.NombrePaciente}", "Ficha Registrada", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Ahora solo se imprimirá si el usuario lo decide
            printPreviewDialogFichaa.ShowDialog();

            SystemSounds.Exclamation.Play();

            btnRegistrarFicha.Enabled = false;
            horaUltimaFicha = DateTime.Now;
            timerFicha.Start();

            LimpiarCampos();
        }

        // Método de impresión de la ficha
        private void printDocumentFicha_PrintPage_1(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            if (historialFichas.Count == 0) return;

            Ficha ficha = historialFichas.Last(); // Obtenemos la última ficha ingresada

            float x = 40;
            float y = 40;
            float espacio = 25;

            Font fontTitulo = new Font("Arial", 18, FontStyle.Bold);
            Font fontSubtitulo = new Font("Arial", 14, FontStyle.Bold);
            Font fontTexto = new Font("Arial", 12);

            // Encabezado
            e.Graphics.DrawString("TORRE MÉDICA VÍA PARK", fontTitulo, Brushes.Black, x, y);
            y += espacio * 2;

            // Datos de la ficha
            e.Graphics.DrawString($"Ficha: {ficha.NumeroFicha}", fontSubtitulo, Brushes.Black, x, y);
            y += espacio;
            e.Graphics.DrawString($"Nombre: {ficha.NombrePaciente}", fontTexto, Brushes.Black, x, y);
            y += espacio;
            e.Graphics.DrawString($"Edad: {ficha.Edad} años", fontTexto, Brushes.Black, x, y);
            y += espacio;
            e.Graphics.DrawString($"Especialidad: {ficha.Especialidad}", fontTexto, Brushes.Black, x, y);
            y += espacio;
            e.Graphics.DrawString($"Prioridad: {ficha.Prioridad}", fontTexto, Brushes.Black, x, y);
            y += espacio;
            e.Graphics.DrawString($"Hora Estimada de Atención: {ficha.HoraEstimadaAtencion:hh:mm tt}", fontTexto, Brushes.Black, x, y);
            y += espacio;
            e.Graphics.DrawString($"Fecha: {ficha.FechaHoraRegistro:dd/MM/yyyy}", fontTexto, Brushes.Black, x, y);
        }




        private void btnBuscarPaciente_Click_1(object sender, EventArgs e)
        {
            string busqueda = txtBuscar.Text.Trim().ToLower();
            var resultados = historialFichas
                .Where(f => f.NombrePaciente.ToLower().Contains(busqueda))
                .ToList();

            // Actualizar el DataGridView con los resultados de la búsqueda
            dgvHistorial.DataSource = null;
            dgvHistorial.DataSource = resultados;
        }

        private void cmbEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Obtener la especialidad seleccionada
            string especialidadSeleccionada = cmbEspecialidad.SelectedItem.ToString();

            // Verificar si la especialidad es Ginecología o Odontología
            if (especialidadSeleccionada == "Ginecología" || especialidadSeleccionada == "Odontología")
            {
                MessageBox.Show($"Especialidad seleccionada: {especialidadSeleccionada}", "Verificación Especialidad", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Ya no llamamos a la impresión aquí, para evitar imprimir automáticamente
        }

        private void btnGuardarFichas_Click(object sender, EventArgs e)
        {
            // Obtener la fecha actual
            string fechaArchivo = DateTime.Now.ToString("yyyyMMdd");
            string rutaFichas = $"Fichas_{fechaArchivo}.txt";

            using (StreamWriter sw = new StreamWriter(rutaFichas))
            {
                foreach (var ficha in historialFichas)
                {
                    // Escribir los datos de cada ficha
                    sw.WriteLine($"Ficha: {ficha.NumeroFicha}");
                    sw.WriteLine($"Nombre: {ficha.NombrePaciente}");
                    sw.WriteLine($"Edad: {ficha.Edad}");
                    sw.WriteLine($"Prioridad: {ficha.Prioridad}");
                    sw.WriteLine($"Especialidad: {ficha.Especialidad}");
                    sw.WriteLine($"Síntomas: {ficha.Sintomas}");
                    sw.WriteLine($"Tratamiento: {ficha.Tratamiento}");
                    sw.WriteLine($"Doctor: {ficha.Doctor}");
                    sw.WriteLine($"Hora estimada de atención: {ficha.HoraEstimadaAtencion:hh:mm tt}");
                    sw.WriteLine($"Fecha de registro: {ficha.FechaHoraRegistro:dd/MM/yyyy}");
                    sw.WriteLine("-----------------------------------------");
                }
            }

            MessageBox.Show("Fichas guardadas correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGuardarHistorial_Click_1(object sender, EventArgs e)
        {
            // Filtrar las fichas del día (las que fueron registradas hoy)
            var historialDia = historialFichas
                .Where(f => f.FechaHoraRegistro.Date == DateTime.Today)
                .ToList();

            if (historialDia.Count == 0)
            {
                MessageBox.Show("No hay fichas registradas hoy para guardar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fechaArchivo = DateTime.Now.ToString("yyyyMMdd");
            string rutaHistorialDia = $"Historial_Dia_{fechaArchivo}.txt";

            using (StreamWriter sw = new StreamWriter(rutaHistorialDia))
            {
                foreach (var ficha in historialDia)
                {
                    // Escribir solo la información esencial del historial
                    sw.WriteLine($"Nombre: {ficha.NombrePaciente}");
                    sw.WriteLine($"Especialidad: {ficha.Especialidad}");
                    sw.WriteLine($"Síntomas: {ficha.Sintomas}");
                    sw.WriteLine($"Tratamiento: {ficha.Tratamiento}");
                    sw.WriteLine($"Doctor: {ficha.Doctor}");
                    sw.WriteLine("-----------------------------------------");
                }
            }

            MessageBox.Show("Historial del día guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnVerFichasHistorial_Click(object sender, EventArgs e)
        {
            // Mostrar un MessageBox para elegir entre ver fichas o historial con opciones 1 o 2
            DialogResult resultado = MessageBox.Show("¿Qué deseas ver?\n1. Fichas registradas\n2. Historial del día",
                                                     "Seleccionar opción",
                                                     MessageBoxButtons.YesNoCancel,
                                                     MessageBoxIcon.Information);

            if (resultado == DialogResult.Yes)
            {
                // Opción 1: Mostrar fichas guardadas
                string fechaArchivo = DateTime.Now.ToString("yyyyMMdd");
                string rutaFichas = $"Fichas_{fechaArchivo}.txt";

                if (File.Exists(rutaFichas))
                {
                    string contenidoFichas = File.ReadAllText(rutaFichas);
                    MessageBox.Show(contenidoFichas, "Fichas registradas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se han guardado fichas aún.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else if (resultado == DialogResult.No)
            {
                // Opción 2: Mostrar historial del día
                string fechaArchivo = DateTime.Now.ToString("yyyyMMdd");
                string rutaHistorialDia = $"Historial_Dia_{fechaArchivo}.txt";

                if (File.Exists(rutaHistorialDia))
                {
                    string contenidoHistorial = File.ReadAllText(rutaHistorialDia);
                    MessageBox.Show(contenidoHistorial, "Historial del día", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se han guardado historiales hoy.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // Método para reiniciar el sistema

        private void btnReiniciarSistema_Click_1(object sender, EventArgs e)
        {
            // Mostrar un mensaje de confirmación antes de reiniciar
            DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas reiniciar todo el sistema?",
                                                     "Reiniciar Sistema",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                // Reiniciar la aplicación cerrando el formulario y abriendo una nueva instancia
                Application.Restart();
                Application.Exit();
            }
        }

        private void btnCerrarSistema_Click(object sender, EventArgs e)
        {
            // Mostrar un mensaje de confirmación antes de cerrar
            DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas cerrar el sistema?",
                                                     "Cerrar Sistema",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                // Cerrar la aplicación
                Application.Exit();
            }
        }
    }
}
