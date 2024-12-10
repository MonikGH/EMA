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


namespace LOGIN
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
            MecanismodeAyudaCorreoElectronico ventanaMecanismoAyudaCorreo = new MecanismodeAyudaCorreoElectronico();
            ventanaMecanismoAyudaCorreo.Show();
        }

        private void btnContraseña_Click(object sender, RoutedEventArgs e)
        {
            MecanismodeAyudaContrasenia ventanaMecanismoAyudaContrasenia = new MecanismodeAyudaContrasenia();
            ventanaMecanismoAyudaContrasenia.Show();
        }
    }
}
