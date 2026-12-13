using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace EMA
{
    public partial class PlanoFestival : Window
    {
        private List<SavedImage> savedImages = new List<SavedImage>();
        private const string SaveFileName = "savedImages.bin"; // Nombre del archivo binario para guardar las posiciones de los elementos del canvas.

        public PlanoFestival(string nombreFestival)
        {
            InitializeComponent();

            // Cambiar la imagen principal según el festival seleccionado
            if (nombreFestival == "Zodiak Festival")
            {
                MainImage.Source = new BitmapImage(new Uri("/ImagesPuntosInteres/ImagesPlano/img_Plano_Ciudad_Deportiva_Tomelloso (Zodiak Festival).png", UriKind.Relative));
            }
            else if (nombreFestival == "Boombastic Festival")
            {
                MainImage.Source = new BitmapImage(new Uri("/ImagesPuntosInteres/ImagesPlano/img_Plano_Recinto_La_Morgal (Boombastic Festival).png", UriKind.Relative));
            }

            Loaded += Window_Loaded; // Asignar el evento de carga de la ventana

            // Suscribir el evento ProcessExit
            AppDomain.CurrentDomain.ProcessExit += CurrentDomain_ProcessExit;
        }

        private void CurrentDomain_ProcessExit(object sender, EventArgs e)
        {
            // Eliminar el archivo de guardado cuando la aplicación se cierra o se detiene la depuración
            if (File.Exists(SaveFileName))
            {
                File.Delete(SaveFileName);
            }
        }

        private void Image_MouseMove(object sender, MouseEventArgs e) // Control movimiento de imágenes.
        {
            if (e.LeftButton == MouseButtonState.Pressed && sender is Image draggedImage)
            {
                DataObject data = new DataObject(typeof(ImageSource), draggedImage.Source);
                DragDrop.DoDragDrop(draggedImage, data, DragDropEffects.Copy);
            }
        }

        private void MainImage_Drop(object sender, DragEventArgs e) // Control de soltar imágenes.
        {
            if (e.Data.GetDataPresent(typeof(ImageSource)))
            {
                ImageSource droppedImageSource = (ImageSource)e.Data.GetData(typeof(ImageSource));
                Point dropPosition = e.GetPosition(MainImage); // Obtener la posición de la imagen en el canvas.

                Image newImage = new Image
                {
                    Source = droppedImageSource,
                    Width = 50,
                    Height = 50
                }; // Crear una nueva imagen con la imagen arrastrada.

                if (MainImage.Parent is Grid parentGrid)
                {
                    Canvas overlayCanvas = GetOrCreateOverlayCanvas(parentGrid); // Crear imagen canvas de la imagen principal.
                    Point canvasDropPosition = e.GetPosition(overlayCanvas); // Calcular la posición de la imagen en el canvas.

                    Canvas.SetLeft(newImage, canvasDropPosition.X - (newImage.Width / 2)); // Establecer la posición (coordenadas) del eje x de la imagen en el canvas.
                    Canvas.SetTop(newImage, canvasDropPosition.Y - (newImage.Height / 2)); // Establecer la posición (coordenadas) del eje y de la imagen en el canvas.

                    overlayCanvas.Children.Add(newImage); // Añadir la imagen(elemento) arrastrada al canvas principal.

                    newImage.Tag = newImage.Source;

                    // Control de posiciones de las imágenes en el canvas para el archivo binario duarnte la sesión de la aplicación.
                    newImage.MouseDown += (s, args) =>
                    {
                        overlayCanvas.Children.Remove(newImage);

                        savedImages.RemoveAll(img => img.Source == GetImageSourceUri(newImage.Source) &&
                                                   Canvas.GetLeft(newImage) == img.X &&
                                                   Canvas.GetTop(newImage) == img.Y);
                    };

                    savedImages.Add(new SavedImage
                    {
                        Source = GetImageSourceUri(newImage.Source),
                        X = canvasDropPosition.X - (newImage.Width / 2),
                        Y = canvasDropPosition.Y - (newImage.Height / 2)
                    });
                }
            }
        }

        private Canvas GetOrCreateOverlayCanvas(Grid parentGrid) // Obtener canvas dentro de un grid para crear las imágenes.
        {
            foreach (var child in parentGrid.Children)
            {
                if (child is Canvas canvas)
                {
                    return canvas;
                }
            }

            Canvas overlayCanvas = new Canvas
            {
                IsHitTestVisible = true
            };
            parentGrid.Children.Add(overlayCanvas);
            return overlayCanvas;
        }

        private string GetImageSourceUri(ImageSource source) // Obtener rutas de las imágenes.
        {
            if (source is BitmapImage bitmapImage && bitmapImage.UriSource != null)
            {
                return bitmapImage.UriSource.ToString();
            }
            else if (source is BitmapFrame bitmapFrame)
            {
                if (bitmapFrame.BaseUri != null)
                {
                    return new Uri(bitmapFrame.BaseUri, bitmapFrame.ToString()).ToString();
                }
            }

            throw new InvalidOperationException("No se pudo obtener una URI válida para la imagen.");
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e) // Evento de cierre de la ventana.
        {
            base.OnClosing(e);

            if (MainImage.Parent is Grid parentGrid)
            {
                Canvas overlayCanvas = GetOrCreateOverlayCanvas(parentGrid);

                savedImages.Clear();

                foreach (UIElement element in overlayCanvas.Children)
                {
                    if (element is Image image)
                    {
                        string source = GetImageSourceUri(image.Source);
                        double x = Canvas.GetLeft(image);
                        double y = Canvas.GetTop(image);

                        savedImages.Add(new SavedImage { Source = source, X = x, Y = y });
                    }
                }

                IFormatter formatter = new BinaryFormatter();
                using (Stream stream = new FileStream(SaveFileName, FileMode.Create, FileAccess.Write))
                {
                    formatter.Serialize(stream, savedImages);
                }
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) // Evento de carga de la ventana.
        {
            if (File.Exists(SaveFileName))
            {
                FileInfo fileInfo = new FileInfo(SaveFileName);
                if (fileInfo.Length > 0)
                {
                    IFormatter formatter = new BinaryFormatter();
                    using (Stream stream = new FileStream(SaveFileName, FileMode.Open, FileAccess.Read))
                    {
                        savedImages = (List<SavedImage>)formatter.Deserialize(stream);
                    }

                    if (savedImages != null && savedImages.Count > 0)
                    {
                        if (MainImage.Parent is Grid parentGrid)
                        {
                            Canvas overlayCanvas = GetOrCreateOverlayCanvas(parentGrid);

                            foreach (var savedImage in savedImages)
                            {
                                Image image = new Image
                                {
                                    Source = new BitmapImage(new Uri(savedImage.Source, UriKind.RelativeOrAbsolute)),
                                    Width = 50,
                                    Height = 50
                                };

                                Canvas.SetLeft(image, savedImage.X);
                                Canvas.SetTop(image, savedImage.Y);

                                overlayCanvas.Children.Add(image);
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("El archivo de guardado está vacío.");
                }
            }
        }

        public void ToggleImageStackPanelEnable(bool activado)
        {
            ImageStackPanel.IsEnabled = activado;
        }
    }
}
