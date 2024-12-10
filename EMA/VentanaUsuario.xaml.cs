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
    /// Lógica de interacción para VentanaUsuario.xaml
    /// </summary>
    public partial class VentanaUsuario : Window
    {
        public VentanaUsuario(String correo)
        {
            InitializeComponent();
            this.txtBoxNombre.Text = "Monica";
            this.txtBoxApellido.Text = "Novillo";
            this.txtBoxCorreo.Text = correo;
            txtBoxUltimoAcceso.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }
    }
}
