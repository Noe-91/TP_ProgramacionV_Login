using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace TrabajoPractico_login.Presentacion
{
    public static class Alertas
    {
        public static void Mostrar(Control contenedor, string mensaje, string tipo)
        {
            foreach (Control control in contenedor.Controls)
            {
                if (control.Name == "pnlAlerta")
                {
                    contenedor.Controls.Remove(control);
                    control.Dispose();
                    break;
                }
            }

            Guna2Panel pnlAlerta = new Guna2Panel();
            pnlAlerta.Name = "pnlAlerta";
            pnlAlerta.Size = new Size(260, 46);
            pnlAlerta.BorderRadius = 10;
            pnlAlerta.FillColor = ObtenerColor(tipo);
            pnlAlerta.ShadowDecoration.Enabled = true;
            pnlAlerta.ShadowDecoration.Depth = 10;
            pnlAlerta.Padding = new Padding(10);
            pnlAlerta.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            int posicionFinalX = contenedor.Width - pnlAlerta.Width - 20;
            int posicionY = 45;

            pnlAlerta.Location = new Point(contenedor.Width + 10, posicionY);

            Label lblIcono = new Label();
            lblIcono.Text = ObtenerIcono(tipo);
            lblIcono.ForeColor = Color.White;
            lblIcono.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblIcono.Size = new Size(28, 46);
            lblIcono.Location = new Point(10, 0);
            lblIcono.TextAlign = ContentAlignment.MiddleCenter;

            Label lblMensaje = new Label();
            lblMensaje.Text = mensaje;
            lblMensaje.ForeColor = Color.White;
            lblMensaje.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblMensaje.AutoSize = false;
            lblMensaje.Location = new Point(45, 0);
            lblMensaje.Size = new Size(200, 46);
            lblMensaje.TextAlign = ContentAlignment.MiddleLeft;

            pnlAlerta.Controls.Add(lblIcono);
            pnlAlerta.Controls.Add(lblMensaje);

            contenedor.Controls.Add(pnlAlerta);
            pnlAlerta.BringToFront();

            Timer timerEntrada = new Timer();
            timerEntrada.Interval = 10;
            timerEntrada.Tick += (s, e) =>
            {
                if (pnlAlerta.Left > posicionFinalX)
                {
                    pnlAlerta.Left -= 15;
                }
                else
                {
                    pnlAlerta.Left = posicionFinalX;
                    timerEntrada.Stop();
                    timerEntrada.Dispose();

                    Timer timerEspera = new Timer();
                    timerEspera.Interval = 2500;
                    timerEspera.Tick += (s2, e2) =>
                    {
                        timerEspera.Stop();
                        timerEspera.Dispose();

                        Timer timerSalida = new Timer();
                        timerSalida.Interval = 10;
                        timerSalida.Tick += (s3, e3) =>
                        {
                            if (pnlAlerta.Left < contenedor.Width + 10)
                            {
                                pnlAlerta.Left += 15;
                            }
                            else
                            {
                                timerSalida.Stop();

                                if (contenedor.Controls.Contains(pnlAlerta))
                                {
                                    contenedor.Controls.Remove(pnlAlerta);
                                    pnlAlerta.Dispose();
                                }

                                timerSalida.Dispose();
                            }
                        };

                        timerSalida.Start();
                    };

                    timerEspera.Start();
                }
            };

            timerEntrada.Start();
        }

        private static Color ObtenerColor(string tipo)
        {
            if (tipo == "success")
                return Color.FromArgb(25, 135, 84);

            if (tipo == "error")
                return Color.FromArgb(220, 53, 69);

            if (tipo == "warning")
                return Color.FromArgb(255, 193, 7);

            return Color.FromArgb(13, 110, 253);
        }

        private static string ObtenerIcono(string tipo)
        {
            if (tipo == "success")
                return "✓";

            if (tipo == "error")
                return "✕";

            if (tipo == "warning")
                return "!";

            return "i";
        }
    }
}