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
    /// Lógica de interacción para PlanoFestival.xaml
    /// </summary>
    public partial class PlanoFestival : Window
    {
        public PlanoFestival()
        {
            InitializeComponent();
        }

        private void Image_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && sender is Image draggedImage)
            {
                DataObject data = new DataObject(typeof(ImageSource), draggedImage.Source);
                DragDrop.DoDragDrop(draggedImage, data, DragDropEffects.Copy);
            }
        }

        // Evento para manejar el soltar en la imagen principal
        private void MainImage_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(ImageSource)))
            {
                ImageSource droppedImageSource = (ImageSource)e.Data.GetData(typeof(ImageSource));
                Point dropPosition = e.GetPosition(MainImage);

                // Crear nueva imagen sobre el plano principal
                Image newImage = new Image
                {
                    Source = droppedImageSource,
                    Width = 50,
                    Height = 50
                };

                // Asegurarnos de que el contenedor permita superposición
                if (MainImage.Parent is Grid parentGrid)
                {
                    // Añadir una capa de Canvas para manejar la posición
                    Canvas overlayCanvas = GetOrCreateOverlayCanvas(parentGrid);
                    Point canvasDropPosition = e.GetPosition(overlayCanvas); // Convertir la posición relativa al Canvas

                    Canvas.SetLeft(newImage, canvasDropPosition.X - (newImage.Width / 2)); // Centrar en el punto de clic
                    Canvas.SetTop(newImage, canvasDropPosition.Y - (newImage.Height / 2));

                    overlayCanvas.Children.Add(newImage);
                }

            }
        }

        // Método para obtener o crear un Canvas sobre la imagen principal
        private Canvas GetOrCreateOverlayCanvas(Grid parentGrid)
        {
            foreach (var child in parentGrid.Children)
            {
                if (child is Canvas canvas)
                {
                    return canvas;
                }
            }

            // Crear un nuevo Canvas si no existe
            Canvas overlayCanvas = new Canvas
            {
                IsHitTestVisible = true  // Permitir que los eventos de arrastre funcionen correctamente
            };
            parentGrid.Children.Add(overlayCanvas);
            return overlayCanvas;
        }
    }
}

