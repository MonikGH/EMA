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
    /// Lógica de interacción para AvisoEliminacion.xaml
    /// </summary>
    public partial class AvisoEliminacion : Window
    {
        public AvisoEliminacion()
        {
            InitializeComponent();
        }

        private void btnNegacionAvisoEli_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }

        private void btnNegacionAvisoEli_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Button boton)
            {
                boton.Background = new SolidColorBrush(Colors.Aqua);
            }
        }

        private void btnNegacionAvisoEli_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Button boton)
            {
                // Establecer el background al color definido en el recurso "Degradado"
                boton.Background = (Brush)FindResource("Degradado");
            }
        }

        private void btnAvisoEli_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Button boton)
            {
                boton.Background = new SolidColorBrush(Colors.Aqua);
            }
        }

        private void btnAvisoEli_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Button boton)
            {
                // Establecer el background al color definido en el recurso "Degradado"
                boton.Background = (Brush)FindResource("Degradado");
            }
        }
    }
}
