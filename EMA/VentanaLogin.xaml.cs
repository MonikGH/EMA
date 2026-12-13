using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


namespace EMA
{
    /// <summary>
    /// Lógica de interacción para VentanaLogin.xaml
    /// </summary>
    public partial class VentanaLogin : Window
    {
        private bool mostrarContrasenia = false; // Bandera para alternar entre mostrar/ocultar
        private string contraseniaReal = string.Empty; // Almacena la contraseña real

        public VentanaLogin()
        {
            InitializeComponent();
            txtBoxContrasenia.Text = string.Empty; // Vacía el contenido inicial
        }

        private void btnCorreoElectronico_Click(object sender, RoutedEventArgs e)
        {
            MecanismoDeAyudaCorreoElectronico ventanaMecanismoAyudaCorreo = new MecanismoDeAyudaCorreoElectronico();
            ventanaMecanismoAyudaCorreo.Show();
        }

        private void btnContraseña_Click(object sender, RoutedEventArgs e)
        {
            MecanismoDeAyudaContrasenia ventanaMecanismoAyudaContrasenia = new MecanismoDeAyudaContrasenia();
            ventanaMecanismoAyudaContrasenia.Show();
        }

        private void btnIniciarSesion_Click(object sender, RoutedEventArgs e)
        {
            // Restablecer estilos predeterminados y ocultar mensajes de error
            this.txtBoxCorreo.ClearValue(Control.BorderBrushProperty);
            this.txtBoxCorreo.ClearValue(Control.BorderThicknessProperty);
            this.txtBoxContrasenia.ClearValue(Control.BorderBrushProperty);
            this.txtBoxContrasenia.ClearValue(Control.BorderThicknessProperty);

            this.lblCorreoError.Visibility = Visibility.Collapsed;
            this.lblCredencialesError.Visibility = Visibility.Collapsed;

            if (checkCredentials())
            {
                // Credenciales válidas: abrir ventana principal
                MainWindow mainWindow = new MainWindow(this.txtBoxCorreo.Text);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                if (!isEmailValid())
                {
                    // Correo no válido
                    this.txtBoxCorreo.BorderBrush = Brushes.Red;
                    this.txtBoxCorreo.BorderThickness = new Thickness(2);
                    this.lblCorreoError.Visibility = Visibility.Visible;
                }
                else
                {
                    // Credenciales incorrectas (correo válido pero contraseña incorrecta)
                    this.txtBoxCorreo.BorderBrush = Brushes.Red;
                    this.txtBoxCorreo.BorderThickness = new Thickness(2);
                    this.txtBoxContrasenia.BorderBrush = Brushes.Red;
                    this.txtBoxContrasenia.BorderThickness = new Thickness(2);
                    this.lblCredencialesError.Visibility = Visibility.Visible;
                }
            }
        }

        private bool isEmailValid()
        {
            string email = this.txtBoxCorreo.Text;
            return String.Equals(email, "monica.novillo@alu.uclm.es") ||
                   String.Equals(email, "elouan.rabaud@alu.uclm.es") ||
                   String.Equals(email, "alberto.lillo1@alu.uclm.es") ||
                   String.Equals(email, "test");
        }

        private bool checkCredentials()
        {
            bool correct_email = isEmailValid();
            bool correct_password = String.Equals(contraseniaReal, "ipolab");

            return correct_email && correct_password;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                // Invoca manualmente el evento Click del botón
                btnIniciarSesion_Click(btnIniciarSesion, new RoutedEventArgs());
            }
        }

        // Cuando presionas una tecla en el txtBoxCorreo
        private void txtBoxCorreo_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // Si se presiona la tecla de flecha hacia abajo (Down)
            if (e.Key == Key.Down)
            {
                // Mover el foco al siguiente TextBox: txtBoxContrasenia
                txtBoxContrasenia.Focus();
            }
        }

        // Cuando presionas una tecla en el txtBoxContrasenia
        private void txtBoxContrasenia_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // Si se presiona la tecla de flecha hacia arriba (Up)
            if (e.Key == Key.Up)
            {
                // Mover el foco al anterior TextBox: txtBoxCorreo
                txtBoxCorreo.Focus();
                return; // No procesar más si se presiona la flecha hacia arriba
            }

            else if (e.Key == Key.Enter)
            {
                // Invoca manualmente el evento Click del botón iniciar sesión
                btnIniciarSesion_Click(btnIniciarSesion, new RoutedEventArgs());
                return;
            }

            else if (e.Key == Key.Back && contraseniaReal.Length > 0)
            {
                // Eliminar el último carácter si se presiona Backspace
                contraseniaReal = contraseniaReal.Substring(0, contraseniaReal.Length - 1);
            }

            else if (e.Key >= Key.A && e.Key <= Key.Z)
            {
                char newChar = (char)(e.Key - Key.A + (Keyboard.IsKeyToggled(Key.CapsLock) ? 'A' : 'a'));
                if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
                {
                    newChar = char.IsUpper(newChar) ? char.ToLower(newChar) : char.ToUpper(newChar);
                }
                contraseniaReal += newChar;
            }
            else if (e.Key >= Key.D0 && e.Key <= Key.D9)
            {
                contraseniaReal += (char)(e.Key - Key.D0 + '0');
            }
            else if (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)
            {
                contraseniaReal += (char)(e.Key - Key.NumPad0 + '0');
            }

            e.Handled = true; // Prevenir la visualización del carácter real
            ActualizarContenidoVisible();
        }

        private void btnVisualizacionContraseña_Click(object sender, RoutedEventArgs e)
        {
            mostrarContrasenia = !mostrarContrasenia; // Alternar entre mostrar y ocultar
            ActualizarContenidoVisible();
        }

        private void ActualizarContenidoVisible()
        {
            if (mostrarContrasenia)
            {
                txtBoxContrasenia.Text = contraseniaReal; // Mostrar la contraseña real
            }
            else
            {
                txtBoxContrasenia.Text = new string('*', contraseniaReal.Length); // Mostrar asteriscos
            }

            txtBoxContrasenia.CaretIndex = txtBoxContrasenia.Text.Length; // Mantener el cursor al final
        }

    }
}
