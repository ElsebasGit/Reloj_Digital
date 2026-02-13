using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MisComponentesLib
{
    public class RelojDigital : UserControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Timer timer1;

        // Propiedades internas
        private string formatoHora = "HH:mm:ss";
        private bool mostrarSegundos = true;
        private Color colorTexto = Color.Black;
        private DateTime? horaAlarma = null;

        // Evento
        public event EventHandler? AlarmaActivada;

        public RelojDigital()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            
            this.Name = "RelojDigital";
            this.Size = new Size(200, 50);
            this.DoubleBuffered = true;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Arial", 20, FontStyle.Bold); 
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        [Category("Configuracion")]
        [Description("Formato de hora")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string FormatoHora 
        { 
            get { return formatoHora; }
            set { formatoHora = value; Invalidate(); } 
        }

        [Category("Configuracion")]
        [Description("Mostrar segundos")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool MostrarSegundos 
        { 
            get { return mostrarSegundos; }
            set 
            { 
                mostrarSegundos = value; 
                if(value) FormatoHora = "HH:mm:ss";
                else FormatoHora = "HH:mm";
            } 
        }

        [Category("Configuracion")]
        [Description("Color del texto")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ColorTexto 
        { 
            get { return colorTexto; }
            set { colorTexto = value; Invalidate(); } 
        }

        [Category("Configuracion")]
        [Description("Hora alarma")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime? HoraAlarma 
        { 
            get { return horaAlarma; }
            set { horaAlarma = value; } 
        }

        public void Iniciar()
        {
             timer1.Start();
        }

        public void Detener()
        {
             timer1.Stop();
        }

        private void Timer1_Tick(object? sender, EventArgs e)
        {
            this.Invalidate();
            
            if (horaAlarma.HasValue)
            {
                var now = DateTime.Now;
                if (now.Hour == horaAlarma.Value.Hour && 
                    now.Minute == horaAlarma.Value.Minute && 
                    now.Second == horaAlarma.Value.Second)
                {
                    AlarmaActivada?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            
            if (this.DesignMode)
            {
                 e.Graphics.DrawString("RelojDigital", this.Font, Brushes.Gray, 0, 0);
                 return;
            }

            string s = DateTime.Now.ToString(formatoHora);
            using (Brush b = new SolidBrush(colorTexto))
            {
                SizeF sz = e.Graphics.MeasureString(s, this.Font);
                float x = (this.Width - sz.Width) / 2;
                float y = (this.Height - sz.Height) / 2;
                e.Graphics.DrawString(s, this.Font, b, x, y);
            }
        }
    }
}
