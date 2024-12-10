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
    /// Lógica de interacción para AvisoModificacion.xaml
    /// </summary>
    public partial class AvisoModificacion : Window
    {
        public AvisoModificacion()
        {
            InitializeComponent();
        }

        private void btnNegacionAvisoModi_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }

        private void btnNegacionAvisoModi_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Button boton)
            {
                boton.Background = new SolidColorBrush(Colors.Aqua);
            }
        }

        private void btnNegacionAvisoModi_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Button boton)
            {
                // Establecer el background al color definido en el recurso "Degradado"
                boton.Background = (Brush)FindResource("Degradado");
            }
        }

        private void btnAvisoModi_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Button boton)
            {
                boton.Background = new SolidColorBrush(Colors.Aqua);
            }
        }

        private void btnAvisoModi_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Button boton)
            {
                // Establecer el background al color definido en el recurso "Degradado"
                boton.Background = (Brush)FindResource("Degradado");
            }
        }
    }
}
