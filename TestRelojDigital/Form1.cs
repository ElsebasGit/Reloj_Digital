using System;
using System.Drawing;
using System.Windows.Forms;
using MisComponentesLib;

namespace TestRelojDigital
{
    public partial class Form1 : Form
    {
        // Variable para el reloj creado por código
        private RelojDigital relojCodigo;

        public Form1()
        {
            // Inicialización de componentes del diseñador (si los hubiera)
            InitializeComponent();
            
            // Llamada a nuetra configuración manual (Opción B)
            CrearRelojPorCodigo();
        }

        private void CrearRelojPorCodigo()
        {
            // 1. Instanciar el control
            relojCodigo = new RelojDigital();

            // 2. Configurar posición y apariencia
            relojCodigo.Location = new Point(50, 80);
            relojCodigo.Size = new Size(400, 100); // Tamaño generoso
            relojCodigo.ColorTexto = Color.DarkSlateBlue;
            relojCodigo.MostrarSegundos = true; // Mostrar segundos
            
            // Configurar Alarma para dentro de 10 segundos desde que se abre la app
            // Así el usuario puede ver la alerta pronto
            relojCodigo.HoraAlarma = DateTime.Now.AddSeconds(10);

            // 3. Suscribirse al evento AlarmaActivada
            relojCodigo.AlarmaActivada += RelojCodigo_AlarmaActivada;

            // 4. Iniciar el reloj (importante para que arranque el Timer)
            relojCodigo.Iniciar();

            // Añado una etiqueta informativa
            Label lblInfo = new Label();
            lblInfo.Text = "La alarma sonará en 10 segundos...";
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(50, 50);
            this.Controls.Add(lblInfo);

            // 5. Añadir el control a la colección del formulario
            this.Controls.Add(relojCodigo);
            
            // Botón Iniciar
            Button btnIniciar = new Button();
            btnIniciar.Text = "Iniciar";
            btnIniciar.Location = new Point(50, 200);
            btnIniciar.Click += (s, e) => relojCodigo.Iniciar();
            this.Controls.Add(btnIniciar);

            // Botón Detener
            Button btnDetener = new Button();
            btnDetener.Text = "Detener";
            btnDetener.Location = new Point(150, 200);
            btnDetener.Click += (s, e) => relojCodigo.Detener();
            this.Controls.Add(btnDetener);
            
            // Ajustes del Form
            this.Text = "Test Reloj Digital - Práctica RA3";
            this.Size = new Size(500, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void RelojCodigo_AlarmaActivada(object sender, EventArgs e)
        {
            // Mostrar mensaje emergente
            MessageBox.Show("¡Es la hora! Alarma disparada correctamente.", 
                            "Alarma Reloj", 
                            MessageBoxButtons.OK, 
                            MessageBoxIcon.Exclamation);
        }
    }
}
