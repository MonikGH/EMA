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
        public VentanaLogin()
        {
            InitializeComponent();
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
            if (checkCredentials())
            {
                MainWindow mainWindow = new MainWindow(this.txtBoxCorreo.Text);
                mainWindow.Show();
                this.Close();
            }
        }

        private bool checkCredentials()
        {
            bool correct_email = false;
            bool correct_password = false;

            if(String.Equals(this.txtBoxCorreo.Text, "monica.novillo@alu.uclm.es")
               || String.Equals(this.txtBoxCorreo.Text, "elouan.rabaud@alu.uclm.es")
               || String.Equals(this.txtBoxCorreo.Text, "alberto.lillo@alu.uclm.es")
               || String.Equals(this.txtBoxCorreo.Text, "test")) { correct_email = true; }
            if(String.Equals(this.txtBoxContrasenia.Text, "ipolab")) { correct_password = true; }

            return correct_email && correct_password;
        }
    }
}
