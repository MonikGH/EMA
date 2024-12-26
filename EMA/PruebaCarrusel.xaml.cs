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
using System.Collections.ObjectModel;


namespace EMA
{
    /// <summary>
    /// Lógica de interacción para PruebaCarrusel.xaml
    /// </summary>
    public partial class PruebaCarrusel : Window
    {
        // Variables para manejar el arrastre
        private bool _isDragging = false;
        private Point _startPoint;
        private double _scrollStartOffset;

        // Colección de imágenes para el carrusel
        public ObservableCollection<string> Images { get; set; }

        public PruebaCarrusel()
        {
            InitializeComponent();
            Images = new ObservableCollection<string>
        {
            "ImagesPuntosInteres/P_Interes1.jpg",
            "ImagesPuntosInteres/P_Interes2.png",
            "ImagesPuntosInteres/P_Interes3.jpeg"
        };
            // Asignar la colección al ItemsControl
            ImageCarousel.ItemsSource = Images;

            // Vincular eventos de ratón
            ImageScrollViewer.PreviewMouseDown += ImageScrollViewer_MouseDown;
            ImageScrollViewer.PreviewMouseMove += ImageScrollViewer_MouseMove;
            ImageScrollViewer.PreviewMouseUp += ImageScrollViewer_MouseUp;
        }

        // Evento: Se inicia el arrastre
        private void ImageScrollViewer_MouseDown(object sender, MouseButtonEventArgs e)
        {
            _isDragging = true;
            _startPoint = e.GetPosition(ImageScrollViewer);
            _scrollStartOffset = ImageScrollViewer.HorizontalOffset;
            ImageScrollViewer.CaptureMouse(); // Captura el ratón
        }

        // Evento: Se realiza el arrastre
        private void ImageScrollViewer_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                // Calcular el desplazamiento
                Point currentPoint = e.GetPosition(ImageScrollViewer);
                double delta = _startPoint.X - currentPoint.X;

                // Actualizar el desplazamiento del ScrollViewer
                ImageScrollViewer.ScrollToHorizontalOffset(_scrollStartOffset + delta);
            }
        }

        // Evento: Se detiene el arrastre
        private void ImageScrollViewer_MouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            ImageScrollViewer.ReleaseMouseCapture(); // Liberar el ratón
        }
    }
}

