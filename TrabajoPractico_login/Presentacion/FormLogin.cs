using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TrabajoPractico_login.Datos;
using TrabajoPractico_login.Negocio;
using Guna.UI2.WinForms;

namespace TrabajoPractico_login.Presentacion
{
    public partial class FormLogin : Form
    {
        private Panel panel;
        private Label lblTitulo;
        private Label lblUsuario;
        private Label lblContrasena;
        private TextBox txtUsuario;
        private TextBox txtContrasena;
        private Button btnIngresar;
        private bool verPassword = false;
        private Label lblOjoPassword;

        public FormLogin()
        {
            InitializeComponent();
            CrearDiseno();
        }

        private void CrearDiseno()
        {
            this.Text = "Login";
            this.ClientSize = new Size(420, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            panel = new Panel();
            panel.Size = new Size(340, 380);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.MinimumSize = this.Size;
            this.MaximumSize = this.Size;
            panel.Left = (this.ClientSize.Width - panel.Width) / 2;
            panel.Top = (this.ClientSize.Height - panel.Height) / 2;
            panel.BackColor = Color.White;
            this.Controls.Add(panel);

            lblTitulo = new Label();
            lblTitulo.Text = "Bienvenido";
            lblTitulo.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(70, 30);
            panel.Controls.Add(lblTitulo);

            var txtUser = new Guna2TextBox();
            txtUser.PlaceholderText = "Usuario";
            txtUser.BorderRadius = 8;
            txtUser.Size = new Size(260, 40);
            txtUser.Location = new Point(40, 120);
            txtUser.FocusedState.BorderColor = Color.FromArgb(13, 110, 253);
            txtUser.HoverState.BorderColor = Color.FromArgb(13, 110, 253);
            panel.Controls.Add(txtUser);

            var txtPass = new Guna2TextBox();
            txtPass.PlaceholderText = "Contraseña";
            txtPass.BorderRadius = 8;
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(260, 40);
            txtPass.Location = new Point(40, 180);
            txtPass.FocusedState.BorderColor = Color.FromArgb(13, 110, 253);
            txtPass.HoverState.BorderColor = Color.FromArgb(13, 110, 253);
            panel.Controls.Add(txtPass);

            lblOjoPassword = new Label();
            lblOjoPassword.Text = "🔒"; // estado oculto
            lblOjoPassword.Font = new Font("Segoe UI Emoji", 12);
            lblOjoPassword.Size = new Size(30, 30);
            lblOjoPassword.Location = new Point(txtPass.Right - 35, txtPass.Top + 6);
            lblOjoPassword.Cursor = Cursors.Hand;
            lblOjoPassword.BackColor = Color.Transparent;
            lblOjoPassword.TextAlign = ContentAlignment.MiddleCenter;
            lblOjoPassword.ForeColor = Color.Gray;

            lblOjoPassword.Click += (s, e) =>
            {
                verPassword = !verPassword;

                txtPass.PasswordChar = verPassword ? '\0' : '*';

                lblOjoPassword.Text = verPassword ? "👁️" : "🔒";
                lblOjoPassword.ForeColor = verPassword ? Color.FromArgb(13, 110, 253) : Color.Gray;

                txtPass.Focus();
            };

            // efecto hover
            lblOjoPassword.MouseEnter += (s, e) =>
            {
                lblOjoPassword.Font = new Font("Segoe UI Emoji", 14);
            };

            lblOjoPassword.MouseLeave += (s, e) =>
            {
                lblOjoPassword.Font = new Font("Segoe UI Emoji", 12);
            };

            panel.Controls.Add(lblOjoPassword);
            lblOjoPassword.BringToFront();

            var btn = new Guna2Button();
            btn.Text = "Ingresar";
            btn.BorderRadius = 10;
            btn.FillColor = Color.FromArgb(13, 110, 253);
            btn.Size = new Size(260, 45);
            btn.Location = new Point(40, 250);

            btn.Click += (s, e) =>
            {
                string usuario = txtUser.Text.Trim();
                string contrasena = txtPass.Text.Trim();

                if (usuario == "")
                {
                    Alertas.Mostrar(this, "Ingresá usuario", "warning");
                    return;
                }

                if (contrasena == "")
                {
                    Alertas.Mostrar(this, "Ingresá contraseña", "warning");
                    return;
                }

                UsuarioService service = new UsuarioService();

                if (service.Login(usuario, contrasena))
                {
                    Alertas.Mostrar(this, "Bienvenido", "success");

                    Timer timer = new Timer();
                    timer.Interval = 900; // milisegundos (0.9 segundos)

                    timer.Tick += (senderTimer, ev) =>
                    {
                        timer.Stop();

                        FormRegistroUsuarios form = new FormRegistroUsuarios(usuario);
                        form.Show();
                        this.Hide();

                        timer.Dispose();
                    };

                    timer.Start();
                  
                }
                else
                {
                    Alertas.Mostrar(this, "Credenciales incorrectas", "error");
                }
            };

            panel.Controls.Add(btn);
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            if (usuario == "")
            {
                Alertas.Mostrar(this, "Ingresá usuario", "warning");
                txtUsuario.Focus();
                return;
            }

            if (contrasena == "")
            {
                Alertas.Mostrar(this, "Ingresá contraseña", "warning");
                txtContrasena.Focus();
                return;
            }

            try
            {
               
                UsuarioService service = new UsuarioService();

                bool loginOk = service.Login(usuario, contrasena);

                if (loginOk)
                {
                    Alertas.Mostrar(this, "Bienvenido", "success");

                    FormRegistroUsuarios form = new FormRegistroUsuarios(usuario);
                    form.Show();

                    this.Hide();
                }
                else
                {
                    Alertas.Mostrar(this, "Credenciales incorrectas", "error");
                    txtContrasena.Clear();
                    txtContrasena.Focus();
                }
            }
            catch (Exception ex)
            {
                Alertas.Mostrar(this, "Error al conectar con la base de datos", "error");
            }
        }
    }
}
