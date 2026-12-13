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
            // Cambiar los datos del usuario según quién accede a la app.
            if (correo == "monica.novillo@alu.uclm.es" || correo == "test")
            {
                ImagenUsuario.Source = new BitmapImage(new Uri("ImagesIconosUsuario/FotoPerfilMonica.jpeg", UriKind.Relative));
                this.txtBoxNombre.Text = "Monica";
                this.txtBoxApellido.Text = "Novillo";
                this.txtBoxCorreo.Text = correo;
                txtBoxUltimoAcceso.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
            else if (correo == "alberto.lillo1@alu.uclm.es")
            {
                ImagenUsuario.Source = new BitmapImage(new Uri("ImagesIconosUsuario/FotoPerfilAlberto.png", UriKind.Relative));
                this.txtBoxNombre.Text = "Alberto";
                this.txtBoxApellido.Text = "Lillo";
                this.txtBoxCorreo.Text = correo;
                txtBoxUltimoAcceso.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
            else if (correo == "elouan.rabaud@alu.uclm.es")
            {
                ImagenUsuario.Source = new BitmapImage(new Uri("ImagesIconosUsuario/FotoPerfilElouan.png", UriKind.Relative));
                this.txtBoxNombre.Text = "Elouan";
                this.txtBoxApellido.Text = "Rabaud";
                this.txtBoxCorreo.Text = correo;
                txtBoxUltimoAcceso.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
        }
    }
}
