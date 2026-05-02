using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;
using TrabajoPractico_login.Negocio;

namespace TrabajoPractico_login.Presentacion
{
    public partial class FormRegistroUsuarios : Form
    {
        private Panel panel;
        private Guna2Panel panelFormulario;
        private Guna2Button btnMostrarRegistro;

        private bool verPassword = false;
        private bool verConfirmar = false;
        private string usuarioLogueado;

        public FormRegistroUsuarios(string usuario)
        {
            InitializeComponent();
            usuarioLogueado = usuario;
            CrearDiseno();
        }

        private void CrearDiseno()
        {
            this.Text = "Panel de usuarios";
            this.ClientSize = new Size(560, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(235, 240, 248);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.MinimumSize = this.Size;
            this.MaximumSize = this.Size;

            panel = new Panel();
            panel.Size = new Size(460, 520);
            panel.Location = new Point(50, 50);
            panel.BackColor = Color.White;
            this.Controls.Add(panel);

            Label lblBienvenida = new Label();
            lblBienvenida.Text = "Bienvenido, " + usuarioLogueado;
            lblBienvenida.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblBienvenida.AutoSize = true;
            lblBienvenida.Location = new Point(40, 35);
            panel.Controls.Add(lblBienvenida);

            Label lblDescripcion = new Label();
            lblDescripcion.Text = "Desde esta pantalla podés agregar nuevos usuarios al sistema.";
            lblDescripcion.Font = new Font("Segoe UI", 10);
            lblDescripcion.ForeColor = Color.Gray;
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(42, 85);
            panel.Controls.Add(lblDescripcion);

            btnMostrarRegistro = new Guna2Button();
            btnMostrarRegistro.Text = "+ Agregar usuario";
            btnMostrarRegistro.BorderRadius = 10;
            btnMostrarRegistro.FillColor = Color.FromArgb(13, 110, 253);
            btnMostrarRegistro.ForeColor = Color.White;
            btnMostrarRegistro.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnMostrarRegistro.Size = new Size(190, 45);
            btnMostrarRegistro.Location = new Point(40, 135);
            panel.Controls.Add(btnMostrarRegistro);

            Guna2Button btnVolver = new Guna2Button();
            btnVolver.Text = "Cerrar sesión";
            btnVolver.BorderRadius = 10;
            btnVolver.FillColor = Color.Gray;
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnVolver.Size = new Size(160, 45);
            btnVolver.Location = new Point(250, 135);
            btnVolver.Click += (s, e) =>
            {
                new FormLogin().Show();
                this.Close();
            };
            panel.Controls.Add(btnVolver);

            panelFormulario = new Guna2Panel();
            panelFormulario.Size = new Size(380, 290);
            panelFormulario.Location = new Point(40, 205);
            panelFormulario.FillColor = Color.FromArgb(248, 249, 250);
            panelFormulario.BorderRadius = 14;
            panelFormulario.Visible = false;
            panelFormulario.ShadowDecoration.Enabled = true;
            panelFormulario.ShadowDecoration.Depth = 8;
            panel.Controls.Add(panelFormulario);

            CrearFormularioRegistro();

            btnMostrarRegistro.Click += (s, e) =>
            {
                panelFormulario.Visible = !panelFormulario.Visible;
                btnMostrarRegistro.Text = panelFormulario.Visible ? "Ocultar formulario" : "+ Agregar usuario";
            };
        }

        private void CrearFormularioRegistro()
        {
            Guna2TextBox txtUser = new Guna2TextBox();
            txtUser.PlaceholderText = "Usuario";
            txtUser.BorderRadius = 8;
            txtUser.Size = new Size(300, 40);
            txtUser.Location = new Point(40, 25);
            panelFormulario.Controls.Add(txtUser);

            Guna2TextBox txtPass = new Guna2TextBox();
            txtPass.PlaceholderText = "Contraseña";
            txtPass.BorderRadius = 8;
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(300, 40);
            txtPass.Location = new Point(40, 85);
            panelFormulario.Controls.Add(txtPass);

            Label lblOjoPassword = CrearIconoPassword(txtPass, () =>
            {
                verPassword = !verPassword;
                txtPass.PasswordChar = verPassword ? '\0' : '*';
                return verPassword;
            });
            panelFormulario.Controls.Add(lblOjoPassword);
            lblOjoPassword.BringToFront();

            Guna2TextBox txtConfirm = new Guna2TextBox();
            txtConfirm.PlaceholderText = "Confirmar contraseña";
            txtConfirm.BorderRadius = 8;
            txtConfirm.PasswordChar = '*';
            txtConfirm.Size = new Size(300, 40);
            txtConfirm.Location = new Point(40, 145);
            panelFormulario.Controls.Add(txtConfirm);

            Label lblOjoConfirmar = CrearIconoPassword(txtConfirm, () =>
            {
                verConfirmar = !verConfirmar;
                txtConfirm.PasswordChar = verConfirmar ? '\0' : '*';
                return verConfirmar;
            });
            panelFormulario.Controls.Add(lblOjoConfirmar);
            lblOjoConfirmar.BringToFront();

            Guna2Button btnRegistrar = new Guna2Button();
            btnRegistrar.Text = "Registrar";
            btnRegistrar.BorderRadius = 10;
            btnRegistrar.FillColor = Color.FromArgb(13, 110, 253);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRegistrar.Size = new Size(300, 45);
            btnRegistrar.Location = new Point(40, 210);

            btnRegistrar.Click += (s, e) =>
            {
                UsuarioService service = new UsuarioService();

                Usuario usuario = new Usuario
                {
                    NombreUsuario = txtUser.Text.Trim(),
                    Contrasena = txtPass.Text.Trim()
                };

                string resultado = service.Registrar(usuario, txtConfirm.Text.Trim());

                if (resultado == "OK")
                {
                    Alertas.Mostrar(this, "Usuario creado correctamente", "success");

                    txtUser.Clear();
                    txtPass.Clear();
                    txtConfirm.Clear();

                    txtPass.PasswordChar = '*';
                    txtConfirm.PasswordChar = '*';
                    verPassword = false;
                    verConfirmar = false;

                    panelFormulario.Visible = false;
                    btnMostrarRegistro.Text = "+ Agregar usuario";
                }
                else
                {
                    Alertas.Mostrar(this, resultado, "warning");
                }
            };

            panelFormulario.Controls.Add(btnRegistrar);
        }

        private Label CrearIconoPassword(Guna2TextBox txtPassword, Func<bool> accionClick)
        {
            Label lblOjo = new Label();
            lblOjo.Text = "🔒";
            lblOjo.Font = new Font("Segoe UI Emoji", 12);
            lblOjo.Size = new Size(30, 30);
            lblOjo.Location = new Point(txtPassword.Right - 35, txtPassword.Top + 6);
            lblOjo.Cursor = Cursors.Hand;
            lblOjo.BackColor = Color.Transparent;
            lblOjo.TextAlign = ContentAlignment.MiddleCenter;
            lblOjo.ForeColor = Color.Gray;

            lblOjo.Click += (s, e) =>
            {
                bool visible = accionClick();

                lblOjo.Text = visible ? "👁️" : "🔒";
                lblOjo.ForeColor = visible ? Color.FromArgb(13, 110, 253) : Color.Gray;
                txtPassword.Focus();
            };

            lblOjo.MouseEnter += (s, e) =>
            {
                lblOjo.Font = new Font("Segoe UI Emoji", 14);
            };

            lblOjo.MouseLeave += (s, e) =>
            {
                lblOjo.Font = new Font("Segoe UI Emoji", 12);
            };

            return lblOjo;
        }
    }
}