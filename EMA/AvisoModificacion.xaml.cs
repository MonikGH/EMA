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
    /// Lógica de interacción para AvisoModificacion.xaml
    /// </summary>
    public partial class AvisoModificacion : Window
    {
        public bool Confirmar { get; private set; }

        public AvisoModificacion()
        {
            InitializeComponent();
        }

        private void btnCancelarAvisoModi_Click(object sender, RoutedEventArgs e)
        {
            this.Confirmar = false;
            this.Close();
        }

        private void btnCancelarAvisoModi_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Button boton)
            {
                boton.Background = new SolidColorBrush(Colors.LightSteelBlue); // Cambio color al botón
            }
        }

        private void btnCancelarAvisoModi_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Button boton)
            {
                // Establecer el background al color definido en el recurso "Degradado"
                boton.Background = (Brush)FindResource("Degradado"); // Cambio color al botón
            }
        }

        private void btnAvisoModi_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Button boton)
            {
                boton.Background = new SolidColorBrush(Colors.LightSteelBlue); // Cambio color al botón
            }
        }

        private void btnAvisoModi_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Button boton)
            {
                // Establecer el background al color definido
                boton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF2A1C78")); // Cambio color al botón
            }
        }

        private void btnAvisoModi_Click(object sender, RoutedEventArgs e)
        {
            this.Confirmar = true;
            this.Close();
        }
    }
}
