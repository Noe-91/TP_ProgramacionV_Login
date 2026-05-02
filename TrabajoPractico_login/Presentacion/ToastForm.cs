using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace TrabajoPractico_login.Presentacion
{
    public partial class ToastForm : Form
    {
        private Label lblMensaje;
        private Timer timer;

        public ToastForm(string mensaje, string tipo)
        {
            InitializeComponent();
            CrearToast(mensaje, tipo);
        }

        private void CrearToast(string mensaje, string tipo)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.Size = new Size(330, 80);
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.BackColor = ObtenerColor(tipo);

            Guna2BorderlessForm borderless = new Guna2BorderlessForm();
            borderless.ContainerControl = this;
            borderless.BorderRadius = 12;

            lblMensaje = new Label();
            lblMensaje.Text = mensaje;
            lblMensaje.ForeColor = Color.White;
            lblMensaje.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblMensaje.AutoSize = false;
            lblMensaje.TextAlign = ContentAlignment.MiddleLeft;
            lblMensaje.Location = new Point(20, 0);
            lblMensaje.Size = new Size(290, 80);
            this.Controls.Add(lblMensaje);

            timer = new Timer();
            timer.Interval = 2500;
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                this.Close();
            };
        }

        private Color ObtenerColor(string tipo)
        {
            if (tipo == "success")
                return Color.FromArgb(25, 135, 84);

            if (tipo == "error")
                return Color.FromArgb(220, 53, 69);

            if (tipo == "warning")
                return Color.FromArgb(255, 193, 7);

            return Color.FromArgb(13, 110, 253);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Rectangle pantalla = Screen.PrimaryScreen.WorkingArea;

            this.Location = new Point(
                pantalla.Right - this.Width - 20,
                pantalla.Bottom - this.Height - 20
            );

            timer.Start();
        }
    }
}