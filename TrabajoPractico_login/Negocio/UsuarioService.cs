using TrabajoPractico_login.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrabajoPractico_login.Datos;

namespace TrabajoPractico_login.Negocio
{
    public class UsuarioService
    {
        private UsuarioRepository repo = new UsuarioRepository();

        public bool Login(string usuario, string contrasena)
        {
            return repo.ValidarLogin(usuario, contrasena);
        }

        public string Registrar(Usuario usuario, string confirmar)
        {
            if (usuario.NombreUsuario == "")
                return "Debe ingresar un usuario";

            if (usuario.Contrasena == "")
                return "Debe ingresar una contraseña";

            if (confirmar == "")
                return "Debe confirmar la contraseña";

            if (usuario.Contrasena != confirmar)
                return "Las contraseñas no coinciden";

            if (repo.ExisteUsuario(usuario.NombreUsuario))
                return "El usuario ya existe";

            bool insertado = repo.InsertarUsuario(usuario.NombreUsuario, usuario.Contrasena);

            return insertado ? "OK" : "Error al registrar";
        }
    }
}
