using SistemPubs.Servicios;

namespace SistemPubs.Controladores
{
    public class ControladorAutenticacion
    {
        private ServicioLogin servicioLogin;
        private int intentosRestantes;

        public int IntentosRestantes => intentosRestantes;

        public ControladorAutenticacion()
        {
            servicioLogin = new ServicioLogin();
            intentosRestantes = 3;
            servicioLogin.CrearUsuarioDemo(); // Crear usuario demo al iniciar
        }

        public bool IniciarSesion(string usuario, string contraseña)
        {
            if (intentosRestantes <= 0)
                return false;

            bool esValido = servicioLogin.ValidarUsuario(usuario, contraseña);
            
            if (!esValido)
            {
                intentosRestantes--;
            }

            return esValido;
        }

        public void ReiniciarIntentos()
        {
            intentosRestantes = 3;
        }
    }
}