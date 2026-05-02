using System.Drawing;
using System.Windows.Forms;

namespace TrabajoPractico_login.Presentacion
{
    public static class Estilos
    {
        public static Color Fondo = Color.FromArgb(245, 247, 250);
        public static Color Blanco = Color.White;
        public static Color Azul = Color.FromArgb(13, 110, 253);
        public static Color AzulHover = Color.FromArgb(11, 94, 215);
        public static Color GrisTexto = Color.FromArgb(60, 60, 60);
        public static Color GrisBoton = Color.FromArgb(233, 236, 239);

        public static Font Titulo = new Font("Segoe UI", 20, FontStyle.Bold);
        public static Font Texto = new Font("Segoe UI", 10);
        public static Font Input = new Font("Segoe UI", 11);
        public static Font Boton = new Font("Segoe UI", 11, FontStyle.Bold);

        public static void AplicarForm(Form form, string titulo)
        {
            form.Text = titulo;
            form.BackColor = Fondo;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
        }

        public static Panel CrearCard(int ancho, int alto, int x, int y)
        {
            Panel panel = new Panel();
            panel.Size = new Size(ancho, alto);
            panel.Location = new Point(x, y);
            panel.BackColor = Blanco;
            panel.BorderStyle = BorderStyle.FixedSingle;
            return panel;
        }

        public static Button BotonPrimario(string texto, int ancho, int alto)
        {
            Button boton = new Button();
            boton.Text = texto;
            boton.Font = Boton;
            boton.Size = new Size(ancho, alto);
            boton.BackColor = Azul;
            boton.ForeColor = Color.White;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Cursor = Cursors.Hand;

            boton.MouseEnter += (s, e) => boton.BackColor = AzulHover;
            boton.MouseLeave += (s, e) => boton.BackColor = Azul;

            return boton;
        }

        public static Button BotonSecundario(string texto, int ancho, int alto)
        {
            Button boton = new Button();
            boton.Text = texto;
            boton.Font = Texto;
            boton.Size = new Size(ancho, alto);
            boton.BackColor = GrisBoton;
            boton.ForeColor = GrisTexto;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Cursor = Cursors.Hand;
            return boton;
        }

        public static Label LabelTitulo(string texto)
        {
            Label label = new Label();
            label.Text = texto;
            label.Font = Titulo;
            label.ForeColor = GrisTexto;
            label.AutoSize = true;
            return label;
        }

        public static Label LabelCampo(string texto)
        {
            Label label = new Label();
            label.Text = texto;
            label.Font = Texto;
            label.ForeColor = GrisTexto;
            label.AutoSize = true;
            return label;
        }

        public static TextBox InputTexto()
        {
            TextBox textBox = new TextBox();
            textBox.Font = Input;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            return textBox;
        }
    }
}