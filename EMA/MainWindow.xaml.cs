using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml.Linq;
using System.IO;
using System.Reflection;
using System.Windows.Navigation;
using System.Text.RegularExpressions;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using System.Security.Cryptography;
using System.Xml.XPath;
using System.Security.Policy;
using System.Linq.Expressions;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using System.Windows.Interop;

namespace EMA
{
    public partial class MainWindow : Window
    {
        private String correo;
        private bool isReadOnlyMode = true; // Estado inicial: Modo Lectura
        private List<string> rutasImagenes; // Lista de rutas de las imágenes
        private List<Festival> festivales;
        private List<ToolTip> toolTipActivos = new List<ToolTip>();
        private decimal tasaConversion = 1.0m; // Usa el sufijo 'm' para definir valores decimales.
        private string simboloMoneda = "€";
        private decimal tasaConversionC = 1.0m; // Usa el sufijo 'm' para definir valores decimales.
        private string simboloMonedaC = "€";
        private Edicion edicionSeleccionada;
        private int estado = 0;
        private bool _isMouseOverPopup = false; // Bandera para saber si el ratón está sobre el Popup
        private DispatcherTimer _closePopupTimer; // Temporizador para evitar cierres rápidos

        // Links a las redes sociales
        string ytFestival = "";
        string ytGrupo = "";
        string igFestival = "";
        string igGrupo = "";
        string xFestival = "";
        string xGrupo = "";

        string rrssSelected = "";
        string rrssSelectedGrupo = "";

        bool ytChanged = false;
        bool igChanged = false;
        bool xChanged = false;

        bool ytChangedG = false;
        bool igChangedG = false;
        bool xChangedG = false;

        string videoPromocional = "";
        bool videoChanged = false;

        string webOficial = "";
        bool webOficialChanged = false;

        string mapa = "";
        bool mapaChanged = false;


        // Variables para manejar el arrastre del carrusel de escenarios
        private bool _isDragging = false;
        private Point _startPoint;
        private double _scrollStartOffset;

        // Colecciones de imágenes para carruseles
        public ObservableCollection<string> ImagesEsc { get; set; }
        public ObservableCollection<string> ImagesGaleriaCarteles { get; set; }
        public ObservableCollection<Escenario> Escenarios { get; set; }
        public ObservableCollection<Escenario> EscenariosFiltrados { get; set; } = new ObservableCollection<Escenario>();
        XDocument xmlDoc = XDocument.Load("festivales.xml"); // Carga tu archivo XML
        private Dictionary<string, List<Escenario>> datosGuardados = new Dictionary<string, List<Escenario>>();

        public MainWindow(String correo)
        {
            this.correo = correo;
            InitializeComponent();
            ToggleEditMode(false);
            string rutaArchivo = "Festivales.xml";
            festivales = CargarFestivales(rutaArchivo);
            FestivalLstB.ItemsSource = festivales.Select(f => f.Nombre).ToList();

            Edicion edicionSeleccion = ObtenerEdicionSeleccionada(); // Método que obtiene la edición seleccionada.

            // Filtrar los artistas de la edición seleccionada.
            lstBoxArtistas.ItemsSource = edicionSeleccionada != null
                ? edicionSeleccionada.Grupos
                    .Select(g => g.Nombre) // Selecciona los nombres de los grupos/artistas
                    .OrderBy(nombre => nombre) // Ordena alfabéticamente
                    .ToList() // Convierte la lista a una lista para asignarla al ItemsSource
                : new List<string>(); // Si no hay edición seleccionada, el ListBox estará vacío.

            lstBoxEscenarios.ItemsSource = edicionSeleccionada != null
                ? edicionSeleccionada.Escenarios
                    .Where(esc => !string.IsNullOrEmpty(esc.Nombre)) // Aseguramos que solo se seleccionen escenarios válidos
                    .Select(esc => esc.Nombre) // Seleccionamos el nombre de cada escenario
                    .OrderBy(nombre => nombre) // Ordena los escenarios alfabéticamente
                    .Distinct() // Eliminamos posibles duplicados
                    .ToList()
                : new List<string>(); // Si no hay edición seleccionada, el ListBox estará vacío.


            Escenarios = new ObservableCollection<Escenario>();
            dgEscenarios.ItemsSource = EscenariosFiltrados; // Asignar la colección al DataGrid
            CargarDatosEnDataGrid();

            ImagesGaleriaCarteles = new ObservableCollection<string>
            {

            };

            // Asignar la colección al ItemsControl
            ImageCarouselGal.ItemsSource = ImagesGaleriaCarteles;

            // Vincular eventos de ratón
            ImageScrollViewerGal.PreviewMouseDown += ImageScrollViewerGal_MouseDown;
            ImageScrollViewerGal.PreviewMouseMove += ImageScrollViewerGal_MouseMove;
            ImageScrollViewerGal.PreviewMouseUp += ImageScrollViewerGal_MouseUp;

            ImagesEsc = new ObservableCollection<string>
        {

        };
            // Asignar la colección al ItemsControl
            ImageCarouselEsc.ItemsSource = ImagesEsc;

            // Vincular eventos de ratón
            ImageScrollViewerEsc.PreviewMouseDown += ImageScrollViewer_MouseDown;
            ImageScrollViewerEsc.PreviewMouseMove += ImageScrollViewer_MouseMove;
            ImageScrollViewerEsc.PreviewMouseUp += ImageScrollViewer_MouseUp;

            this.PreviewMouseDown += Window_PreviewMouseDown;


            // Configuración del temporizador
            _closePopupTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(1000) // Retraso antes de cerrar el Popup
            };
            _closePopupTimer.Tick += ClosePopupTimer_Tick;
        }

        private void Window_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            for (int i = this.toolTipActivos.Count - 1; i >= 0; i--)
            {
                ToolTip tt = this.toolTipActivos[i];
                if (tt.IsOpen)
                {
                    tt.IsOpen = false; // Cierra el ToolTip
                    this.toolTipActivos.Remove(tt); // Elimina el ToolTip de la colección
                }
            }
        }


        private void CargarGaleria(List<string> rutasImagenes)
        {
            try
            {
                // Limpia la colección antes de agregar nuevas imágenes
                ImagesGaleriaCarteles.Clear();

                if (rutasImagenes == null || rutasImagenes.Count == 0)
                {
                    throw new Exception("No hay imágenes para mostrar.");
                }

                // Agregar rutas de imágenes a la colección
                foreach (var ruta in rutasImagenes)
                {
                    if (!string.IsNullOrEmpty(ruta))
                    {
                        ImagesGaleriaCarteles.Add(ruta);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la galería: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CargarImagesEsce(List<string> rutasImagenes)
        {
            try
            {
                // Limpia la colección antes de agregar nuevas imágenes
                ImagesEsc.Clear();

                if (rutasImagenes == null || rutasImagenes.Count == 0)
                {
                    throw new Exception("No hay imágenes para mostrar.");
                }

                // Agregar rutas de imágenes a la colección
                foreach (var ruta in rutasImagenes)
                {
                    if (!string.IsNullOrEmpty(ruta))
                    {
                        ImagesEsc.Add(ruta);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la galería: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Método para alternar entre modos de lectura y escritura
        private void ToggleEditMode(bool isEditMode)
        {
            isReadOnlyMode = !isEditMode;

            // Deshabilitar o habilitar todos los controles del TabControl
            foreach (TabItem tabItem in MainTabControl.Items)
            {
                if (tabItem.Content is Panel panel) // Asegúrate de que el contenido sea un contenedor (StackPanel, Grid, etc.)
                {
                    ToggleControls(panel, isEditMode);
                }
            }
            EliminarBtn.IsHitTestVisible = isEditMode;
            ModificarBtn.IsHitTestVisible = isEditMode;
            AñadirBtn.IsHitTestVisible = isEditMode;

            double opacity = isEditMode ? 1.0 : 0.5;
            EliminarBtn.Opacity = opacity;
            ModificarBtn.Opacity = opacity;
            AñadirBtn.Opacity = opacity;
        }
        private void ToggleControls(UIElement element, bool isEnabled)
        {
            if (element is Button specificButton &&
                (specificButton.Name == "btnYoutubeD" || specificButton.Name == "btnInstagramD" || specificButton.Name == "btnXD" ||
                specificButton.Name == "BtnAnterior" || specificButton.Name == "BtnSiguiente" ||
                specificButton.Name == "btnYoutubeA" || specificButton.Name == "btnInstagramA" || specificButton.Name == "btnXA" ||
                specificButton.Name == "btnYoutubeE" || specificButton.Name == "btnInstagramE" || specificButton.Name == "btnXE" ||
                specificButton.Name == "btnMyMaps" || specificButton.Name == "btnMapaPlanoPInteres"))
            {
                // Dejar habilitados estos botones específicos
                specificButton.IsEnabled = true;
                return;
            }

            if (element is Button visibilityButton &&
                (visibilityButton.Name == "btnCargarImagenCartel" || visibilityButton.Name == "btnCargarImagenPInteres"))
            {
                // Ocultar en modo lectura, mostrar en modo escritura
                visibilityButton.Visibility = isEnabled ? Visibility.Visible : Visibility.Collapsed;
                return;
            }

            if (element is ComboBox moneyCombo &&
                (moneyCombo.Name == "comboMoney"|| moneyCombo.Name == "comboMoneyC"))
            {
                // Dejar habilitados estos botones específicos
                moneyCombo.IsEnabled = true;
                return;
            }


            if (element is RadioButton specificRadioButton &&
                (specificRadioButton.Name == "rbNormal" || specificRadioButton.Name == "rbVIP"))
            {
                specificRadioButton.IsEnabled = true;
                return;
            }
            if (element is TextBox textBox)
            {
                textBox.IsReadOnly = !isEnabled;
            }
            else if (element is DatePicker datePicker)
            {
                datePicker.IsEnabled = isEnabled;
            }
            else if (element is ComboBox comboBox)
            {
                comboBox.IsEnabled = isEnabled;
            }
            else if (element is RadioButton radioButton)
            {
                radioButton.IsEnabled = isEnabled;
            }
            else if (element is Button button)
            {
                button.IsEnabled = isEnabled;
            }

            else if (element is DataGrid dataGrid)
            {

                // Hacer que las columnas sean también no editables cuando el DataGrid está en solo lectura.
                foreach (var column in dataGrid.Columns)
                {
                    column.IsReadOnly = !isEnabled;
                }
            }

            else if (element is Panel panel)
            {
                foreach (UIElement child in panel.Children)
                {
                    ToggleControls(child, isEnabled);
                }
            }
            else if (element is ContentControl contentControl && contentControl.Content is UIElement content)
            {
                // Maneja casos como GroupBox u otros controles que tengan contenido
                ToggleControls(content, isEnabled);
            }
        }

        private void ModoLecturaBtn_Click(object sender, RoutedEventArgs e)
        {
            estado = 0;
            btnRRSSFestivales.Visibility = Visibility.Collapsed;
            txtBoxModRRSS.Visibility = Visibility.Collapsed;
            btnModVideo.Visibility = Visibility.Collapsed;
            txtBoxModVideo.Visibility = Visibility.Collapsed;
            txtBoxModRRSSGrupos.Visibility = Visibility.Collapsed;
            btnRRSSGrupos.Visibility = Visibility.Collapsed;
            btnModWeb.Visibility = Visibility.Collapsed;
            txtBoxModWeb.Visibility = Visibility.Collapsed;
            txtBoxModMapa.Visibility = Visibility.Collapsed;
            btnModMapa.Visibility = Visibility.Collapsed;
            btnAñadirArtista.Visibility = Visibility.Collapsed;
            btnModificarArtista.Visibility = Visibility.Collapsed;
            btnEliminarArtista.Visibility = Visibility.Collapsed;
            ToggleEditMode(false);
        } 
        private void ModoEscrituraBtn_Click(object sender, RoutedEventArgs e)
        {
            estado = 1;
            btnRRSSFestivales.Visibility = Visibility.Visible;
            txtBoxModRRSS.Visibility = Visibility.Visible;
            btnModVideo.Visibility = Visibility.Visible;
            txtBoxModVideo.Visibility = Visibility.Visible;
            txtBoxModRRSSGrupos.Visibility = Visibility.Visible;
            btnRRSSGrupos.Visibility = Visibility.Visible;
            btnModWeb.Visibility = Visibility.Visible;
            txtBoxModWeb.Visibility = Visibility.Visible;
            txtBoxModMapa.Visibility= Visibility.Visible;
            btnModMapa.Visibility = Visibility.Visible;
            btnAñadirArtista.Visibility = Visibility.Visible;
            btnEliminarArtista.Visibility = Visibility.Visible;
            btnModificarArtista.Visibility = Visibility.Visible;
            txtBoxModRRSS.Text = "Pulse una red social para modificar el link";
            txtBoxModVideo.Text = "Introduzca una url y pulse el botón a la derecha para modificar";
            txtBoxModRRSSGrupos.Text = "Pulse una red social para modificar el link";
            txtBoxModWeb.Text = "Introduzca una url y pulse el botón a la derecha para modificar";
            txtBoxModMapa.Text = "Introduzca una url y pulse el botón a la derecha para modificar";
            ToggleEditMode(true);
        }

        // Método para abrir un enlace en el navegador
        private void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo abrir el enlace: {url}\nError: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnModVideo_Click(object sender, RoutedEventArgs e)
        {
            if (edicionSeleccionada != null)
            {
                videoPromocional = txtBoxModVideo.Text;
                videoChanged = true;
                txtBoxModVideo.Text = "Correcto! Pulsa modificar para guardar los cambios";
            }
            else
            {
                MessageBox.Show("Selecciona un festival y una edición", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

            }

        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }

        private void btnModWeb_Click(object sender, RoutedEventArgs e)
        {
            if (edicionSeleccionada != null && lstBoxArtistas.SelectedItem != null)
            {
                webOficial = txtBoxModWeb.Text;
                webOficialChanged = true;
                txtBoxModWeb.Text = "Correcto! Pulsa modificar para guardar los cambios";
            }
            else
            {
                MessageBox.Show("Selecciona un festival, una edición y un artista", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnRRSSFestivales_Click(object sender, RoutedEventArgs e)
        {
            if (rrssSelected.Equals("yt"))
            {
                ytFestival = txtBoxModRRSS.Text;
                ytChanged = true;
            }
            else if (rrssSelected.Equals("ig"))
            {
                igFestival = txtBoxModRRSS.Text;
                igChanged = true;
            }
            else if (rrssSelected.Equals("x"))
            {
                xFestival = txtBoxModRRSS.Text;
                xChanged = true;
            }

            txtBoxModRRSS.Text = "Correcto! Pulsa modificar para guardar los cambios";
        }

        private void btnRRSSGrupos_Click(object sender, RoutedEventArgs e)
        {
            if (rrssSelectedGrupo.Equals("yt"))
            {
                ytGrupo = txtBoxModRRSSGrupos.Text;
                ytChangedG = true;
            }
            else if (rrssSelectedGrupo.Equals("ig"))
            {
                igGrupo = txtBoxModRRSSGrupos.Text;
                igChangedG = true;
            }
            else if (rrssSelectedGrupo.Equals("x"))
            {
                xGrupo = txtBoxModRRSSGrupos.Text;
                xChanged = true;
            }
            txtBoxModRRSSGrupos.Text = "Correcto! Pulsa modificar para guardar los cambios";
        }

        private void btnYoutube_Click(object sender, RoutedEventArgs e)
        {
            if (FestivalLstB.SelectedItem != null)
            {
                if (estado == 0)
                {
                    OpenUrl(festivales.FirstOrDefault(f => f.Nombre.Equals(FestivalLstB.SelectedItem.ToString())).ytLink);
                }
                else
                {
                    rrssSelected = "yt";
                    txtBoxModRRSS.Text = "Introduzca el link para YouTube";
                }
            }
            else
            {
                MessageBox.Show($"Selecciona un festival primero", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void btnInstagram_Click(object sender, RoutedEventArgs e)
        {
            if (FestivalLstB.SelectedItem != null)
            {
                if (estado == 0)
                {
                    OpenUrl(festivales.FirstOrDefault(f => f.Nombre.Equals(FestivalLstB.SelectedItem.ToString())).igLink);
                }
                else
                {
                    rrssSelected = "ig";
                    txtBoxModRRSS.Text = "Introduzca el link para Instagram";
                }
            }
            else
            {
                MessageBox.Show($"Selecciona un festival primero", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private void btnX_Click(object sender, RoutedEventArgs e)
        {
            if (FestivalLstB.SelectedItem != null)
            {
                if (estado == 0)
                {
                    OpenUrl(festivales.FirstOrDefault(f => f.Nombre.Equals(FestivalLstB.SelectedItem.ToString())).xLink);
                }
                else
                {
                    rrssSelected = "x";
                    txtBoxModRRSS.Text = "Introduzca el link para X";
                }
            }
            else
            {
                MessageBox.Show($"Selecciona un festival primero", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnYoutubeGrupo_Click(object sender, RoutedEventArgs e)
        {
            if (FestivalLstB.SelectedItem != null && EdicionLstB.SelectedItem != null)
            {
                if (lstBoxArtistas.SelectedItem != null)
                {
                    if (estado == 0)
                    {
                        var edicion = festivales.FirstOrDefault(f => f.Nombre.Equals(FestivalLstB.SelectedItem.ToString())).Ediciones.FirstOrDefault(ed => ed.Anio.Equals(EdicionLstB.SelectedItem.ToString()));
                        var grupo = edicion.Grupos.FirstOrDefault(g => g.Nombre.Equals(lstBoxArtistas.SelectedItem.ToString()));
                        OpenUrl(grupo.ytLink);
                    }
                    else
                    {
                        rrssSelectedGrupo = "yt";
                        txtBoxModRRSSGrupos.Text = "Introduzca el link para YouTube";
                    }
                }
                else
                {
                    MessageBox.Show($"Selecciona un grupo", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

                }
            }
            else
            {
                MessageBox.Show($"Selecciona un festival y una edición primero", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnInstagramGrupo_Click(object sender, RoutedEventArgs e)
        {
            if (FestivalLstB.SelectedItem != null && EdicionLstB.SelectedItem != null)
            {
                if (lstBoxArtistas.SelectedItem != null)
                {
                    if (estado == 0)
                    {
                        var edicion = festivales.FirstOrDefault(f => f.Nombre.Equals(FestivalLstB.SelectedItem.ToString())).Ediciones.FirstOrDefault(ed => ed.Anio.Equals(EdicionLstB.SelectedItem.ToString()));
                        var grupo = edicion.Grupos.FirstOrDefault(g => g.Nombre.Equals(lstBoxArtistas.SelectedItem.ToString()));
                        OpenUrl(grupo.igLink);
                    }
                    else
                    {
                        rrssSelectedGrupo = "ig";
                        txtBoxModRRSSGrupos.Text = "Introduzca el link para Instagram";
                    }
                }
                else
                {
                    MessageBox.Show($"Selecciona un grupo", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

                }
            }
            else
            {
                MessageBox.Show($"Selecciona un festival y una edición primero", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnXGrupo_Click(object sender, RoutedEventArgs e)
        {
            if (FestivalLstB.SelectedItem != null && EdicionLstB.SelectedItem != null)
            {
                if (lstBoxArtistas.SelectedItem != null)
                {
                    if (estado == 0)
                    {
                        var edicion = festivales.FirstOrDefault(f => f.Nombre.Equals(FestivalLstB.SelectedItem.ToString())).Ediciones.FirstOrDefault(ed => ed.Anio.Equals(EdicionLstB.SelectedItem.ToString()));
                        var grupo = edicion.Grupos.FirstOrDefault(g => g.Nombre.Equals(lstBoxArtistas.SelectedItem.ToString()));
                        OpenUrl(grupo.xLink);
                    }
                    else
                    {
                        rrssSelectedGrupo = "x";
                        txtBoxModRRSSGrupos.Text = "Introduzca el link para X";
                    }
                }
                else
                {
                    MessageBox.Show($"Selecciona un grupo", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

                }
            }
            else
            {
                MessageBox.Show($"Selecciona un festival y una edición primero", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Actualiza las migas de pan dinámicamente
        private void AddBreadcrumb(string breadcrumbText)
        {
            // Eliminar cualquier nivel existente después de "Festival"
            if (BreadcrumbPanel.Children.Count > 2)
            {
                while (BreadcrumbPanel.Children.Count > 3)
                {
                    BreadcrumbPanel.Children.RemoveAt(3);
                }
            }

            // Añadir el separador " > "
            var separator = new TextBlock
            {
                Text = " > ",
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 5, 0)
            };
            BreadcrumbPanel.Children.Add(separator);

            // Añadir el nuevo nivel
            var breadcrumb = new TextBlock
            {
                Text = breadcrumbText,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Blue,
                Cursor = Cursors.Hand,
                Margin = new Thickness(0, 0, 5, 0)
            };

            breadcrumb.MouseDown += Breadcrumb_Click;

            BreadcrumbPanel.Children.Add(breadcrumb);
        }

        private void Breadcrumb_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is TextBlock breadcrumb)
            {
                MessageBox.Show($"Navegaste a: {breadcrumb.Text}");
            }
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl tabControl)
            {
                if (tabControl.SelectedItem == DetallesTI)
                    AddBreadcrumb("Detalles");
                else if (tabControl.SelectedItem == ArtistasTI)
                    AddBreadcrumb("Artistas");
                else if (tabControl.SelectedItem == EscenariosTI)
                    AddBreadcrumb("Escenarios");
            }
        }
        private List<Festival> CargarFestivales(string rutaArchivo)
        {
            var festivales = new List<Festival>();

            try
            {
                var xml = XDocument.Load(rutaArchivo);
                festivales = xml.Descendants("Festival").Select(festival => new Festival
                {
                    Nombre = festival.Element("Nombre")?.Value,
                    Ubicacion = festival.Element("Ubicacion")?.Value,
                    ytLink = festival.Element("ytLink")?.Value,
                    igLink = festival.Element("igLink")?.Value,
                    xLink = festival.Element("xLink")?.Value,
                    mapaLink = festival.Element("mapaLink")?.Value,
                    Ediciones = festival.Descendants("Edicion").Select(edicion => new Edicion
                    {
                        Anio = edicion.Element("Anio")?.Value,
                        FechaInicio = DateTime.TryParse(edicion.Element("FechaInicio")?.Value, out var fechaInicio) ? fechaInicio : DateTime.MinValue,
                        FechaFin = DateTime.TryParse(edicion.Element("FechaFin")?.Value, out var fechaFin) ? fechaFin : DateTime.MinValue,
                        Estado = edicion.Element("Estado")?.Value,
                        PrecioVIP = decimal.TryParse(edicion.Element("PrecioVIP")?.Value, out var precioVIP) ? precioVIP : 0,
                        PrecioNormal = decimal.TryParse(edicion.Element("PrecioNormal")?.Value, out var precioNormal) ? precioNormal : 0,
                        VideoPromocional = edicion.Element("VideoPromocional")?.Value,
                        Galeria = edicion.Element("Galeria")?.Elements("Imagen").Select(img => img.Value).ToList(),
                        ImgEscP = edicion.Element("ImgEscP")?.Elements("Imagen").Select(img => img.Value).ToList(),
                        Patrocinadores = edicion.Element("Patrocinadores")?.Elements("Imagen").Select(img => img.Value).ToList(),
                        Grupos = edicion.Descendants("Grupo").Select(grupo => new Grupo
                        {
                            Nombre = grupo.Element("Nombre")?.Value,
                            Genero = grupo.Element("Genero")?.Value,
                            Biografia = grupo.Element("Biografia")?.Value,
                            Contacto = grupo.Element("Contacto")?.Value,
                            Cache = decimal.TryParse(grupo.Element("Cache")?.Value, out var cache) ? cache : 0,
                            Escenario = grupo.Element("Escenario")?.Value,
                            Dia = DateTime.TryParse(grupo.Element("Dia")?.Value, out var dia) ? dia : DateTime.MinValue,
                            Hora = grupo.Element("Hora")?.Value,
                            Estado = grupo.Element("Estado")?.Value,
                            Alojamiento = grupo.Element("Alojamiento")?.Value,
                            Peticiones = grupo.Element("Peticiones")?.Value,
                            Artistas = grupo.Descendants("Artista").Select(artista => new Artista
                            {
                                ImagenRuta = artista.Element("ImagenRuta")?.Value,
                                NombreReal = artista.Element("NombreReal")?.Value,
                                Direccion = artista.Element("Direccion")?.Value,
                                NumeroTelf = decimal.TryParse(artista.Element("NumeroTelefono")?.Value, out var numeroTelf) ? numeroTelf : 0,
                                Correo = artista.Element("Correo")?.Value,
                            }).ToList(),
                            ytLink = grupo.Element("ytLink")?.Value,
                            igLink = grupo.Element("igLink")?.Value,
                            xLink = grupo.Element("xLink")?.Value,
                            Web = grupo.Element("Web")?.Value,
                        }).ToList(),
                        Escenarios = edicion.Descendants("Escenario").Select(escenario => new Escenario
                        {
                            Nombre = escenario.Element("Nombre")?.Value,
                            Aforo = int.TryParse(escenario.Element("Aforo")?.Value, out var aforo) ? aforo : 0,
                            Ubicacion = escenario.Element("Ubicacion")?.Value,
                            Grupo = escenario.Element("Grupo")?.Value,
                            Dia = DateTime.TryParse(escenario.Element("Dia")?.Value, out var dia) ? dia : DateTime.MinValue,
                            Hora = escenario.Element("Hora")?.Value,
                        }).ToList(),
                    }).ToList()
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el XML: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return festivales;
        }

        private void FestivalLstB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LimpiarFestival();
            LimpiarTodosLosCampos();
            LimpiarEscenario();
            if (FestivalLstB.SelectedItem != null)
            {
                string nombreFestival = FestivalLstB.SelectedItem.ToString();
                var festivalSeleccionado = festivales.FirstOrDefault(f => f.Nombre == nombreFestival);
                txtNombre.Text = FestivalLstB.SelectedItem.ToString();
                if (festivalSeleccionado != null)
                {
                    // Llenar el ListBox de ediciones con los años
                    EdicionLstB.ItemsSource = festivalSeleccionado.Ediciones.Select(ed => ed.Anio).ToList();
                }
            }
        }
        private void EdicionLstB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LimpiarFestival();
            if (FestivalLstB.SelectedItem != null && EdicionLstB.SelectedItem != null)
            {
                string nombreFestival = FestivalLstB.SelectedItem.ToString();
                string anioEdicion = EdicionLstB.SelectedItem.ToString();

                var festivalSeleccionado = festivales.FirstOrDefault(f => f.Nombre == nombreFestival);
                edicionSeleccionada = festivalSeleccionado?.Ediciones.FirstOrDefault(ed => ed.Anio == anioEdicion);

                if (edicionSeleccionada != null)
                {
                    // Mostrar datos de la edición seleccionada
                    txtNombre.Text = festivalSeleccionado.Nombre;
                    txtUbicacion.Text = festivalSeleccionado.Ubicacion;
                    dpFechaInicio.SelectedDate = edicionSeleccionada.FechaInicio;
                    dpFechaFin.SelectedDate = edicionSeleccionada.FechaFin;

                    // Mostrar el estado del concierto marcando el RadioButton correspondiente
                    MarcarEstado(edicionSeleccionada.Estado);

                    // Establecer un precio inicial dependiendo del tipo de entrada seleccionado
                    ActualizarPrecioEntrada(edicionSeleccionada);
                    if (!string.IsNullOrEmpty(edicionSeleccionada.VideoPromocional))
                    {
                        hlVideo.NavigateUri = new Uri(edicionSeleccionada.VideoPromocional);
                    }

                    txtBoxModRRSS.Text = "Pulse una red social para modificar el link";
                    txtBoxModVideo.Text = "Introduzca una url y pulse el botón a la derecha para modificar";
                    txtBoxModRRSSGrupos.Text = "Pulse una red social para modificar el link";

                    // Cargar las rutas de la galería de imágenes desde el XML
                    rutasImagenes = edicionSeleccionada.Galeria;
                    if (rutasImagenes != null && rutasImagenes.Count > 0)
                    {
                        CargarGaleria(rutasImagenes);
                    }
                    else
                    {
                        ImagesGaleriaCarteles.Clear(); // Limpia el carrusel si no hay imágenes
                    }


                    // Mostrar patrocinadores
                    MostrarPatrocinadores(edicionSeleccionada.Patrocinadores);

                    if (edicionSeleccionada.Grupos != null && edicionSeleccionada.Grupos.Count > 0)
                    {
                        // Asignar los nombres de los artistas al ListBox
                        edicionSeleccionada.Escenarios.RemoveAll(es => string.IsNullOrWhiteSpace(es.Nombre));
                        lstBoxArtistas.ItemsSource = edicionSeleccionada.Grupos.Select(a => a.Nombre).OrderBy(nombre => nombre).ToList();// Ordena alfabéticamente.ToList();
                        cmBoxEscenario.ItemsSource = edicionSeleccionada.Escenarios.Where(esc => !string.IsNullOrEmpty(esc.Nombre)).Select(es => es.Nombre).ToList();
                    }
                    else
                    {
                        // Limpiar el ListBox si no hay artistas
                        lstBoxArtistas.ItemsSource = null;
                    }

                    if (edicionSeleccionada.Escenarios != null && edicionSeleccionada.Escenarios.Count > 0)
                    {
                        // Asignar los nombres de los escenarios al ListBox
                        lstBoxEscenarios.ItemsSource = edicionSeleccionada.Escenarios.Where(esc => !string.IsNullOrEmpty(esc.Nombre)).Select(esc => esc.Nombre).OrderBy(nombre => nombre).Distinct().ToList();
                    }
                    else
                    {
                        // Limpiar el ListBox si no hay escenarios
                        lstBoxEscenarios.ItemsSource = null;
                    }
                }
            }
        }

        private void MarcarEstado(string estado)
        {
            // Desmarca todos los RadioButtons
            rbPlaneado.IsChecked = false;
            rbPasado.IsChecked = false;
            rbCancelado.IsChecked = false;

            // Marca el RadioButton correspondiente
            switch (estado)
            {
                case "Planeado":
                    rbPlaneado.IsChecked = true;
                    break;
                case "Pasado":
                    rbPasado.IsChecked = true;
                    break;
                case "Cancelado":
                    rbCancelado.IsChecked = true;
                    break;
                default:
                    MessageBox.Show("Estado desconocido en el XML.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    break;
            }
        }


        private void TipoEntrada_Checked(object sender, RoutedEventArgs e)
        {
            if (FestivalLstB.SelectedItem != null && EdicionLstB.SelectedItem != null)
            {
                string nombreFestival = FestivalLstB.SelectedItem.ToString();
                string anioEdicion = EdicionLstB.SelectedItem.ToString();

                var festivalSeleccionado = festivales.FirstOrDefault(f => f.Nombre == nombreFestival);
                var edicionSeleccionada = festivalSeleccionado?.Ediciones.FirstOrDefault(ed => ed.Anio == anioEdicion);

                if (edicionSeleccionada != null)
                {
                    // Actualizar el precio de la entrada dependiendo del tipo seleccionado
                    ActualizarPrecioEntrada(edicionSeleccionada);
                }

                if (rbVIP.IsChecked == true)
                {
                    txtPrecioEntradaVIP.Visibility = Visibility.Visible;
                    txtPrecioEntradaNormal.Visibility = Visibility.Collapsed;
                }
                else if (rbNormal.IsChecked == true)
                {
                    txtPrecioEntradaVIP.Visibility = Visibility.Collapsed;
                    txtPrecioEntradaNormal.Visibility = Visibility.Visible;
                }
            }
        }

        private void ActualizarPrecioEntrada(Edicion edicionSeleccionada)
        {

            if (rbVIP.IsChecked == true)
            {
                decimal precioConvertido = edicionSeleccionada.PrecioVIP * (decimal)tasaConversion;
                txtPrecioEntradaVIP.Text = $"{precioConvertido} {simboloMoneda}";
                txtPrecioEntradaVIP.Visibility = Visibility.Visible;
                txtPrecioEntradaNormal.Visibility = Visibility.Collapsed;

            }
            else if (rbNormal.IsChecked == true)
            {
                decimal precioConvertido = edicionSeleccionada.PrecioNormal * (decimal)tasaConversion;
                txtPrecioEntradaNormal.Text = $"{precioConvertido} {simboloMoneda}";
                txtPrecioEntradaNormal.Visibility = Visibility.Visible;
                txtPrecioEntradaVIP.Visibility = Visibility.Collapsed;
            }
        }



        private void EliminarBtn_Click(object sender, RoutedEventArgs e)
        {
            int selectedTab = MainTabControl.SelectedIndex;
            AvisoEliminacion aviso = new AvisoEliminacion();
            aviso.ShowDialog();

            if (aviso.Confirmar)
            {
                switch (selectedTab)
                {
                    case 0:
                        EliminarFestival();
                        break;
                    case 1:
                        EliminarArtista();
                        break;
                    case 2:
                        EliminarEscenario();
                        break;
                }
            }

        }

        private void EliminarFestival()
        {
            try
            {
                // Verifica si hay un festival seleccionado
                if (FestivalLstB.SelectedItem != null)
                {
                    string nombreFestival = FestivalLstB.SelectedItem.ToString();
                    var festivalSeleccionado = festivales.FirstOrDefault(f => f.Nombre == nombreFestival);

                    if (festivalSeleccionado != null)
                    {
                        // Si hay una edición seleccionada, elimina solo la edición
                        if (EdicionLstB.SelectedItem != null)
                        {
                            string anioEdicion = EdicionLstB.SelectedItem.ToString();
                            var edicionSeleccionada = festivalSeleccionado.Ediciones.FirstOrDefault(ed => ed.Anio == anioEdicion);

                            if (edicionSeleccionada != null)
                            {
                                // Elimina la edición de la lista
                                festivalSeleccionado.Ediciones.Remove(edicionSeleccionada);

                                // Actualiza la lista de ediciones en el ListBox
                                EdicionLstB.ItemsSource = festivalSeleccionado.Ediciones.Select(ed => ed.Anio).ToList();
                                MessageBox.Show($"Edición {anioEdicion} eliminada correctamente.", "Eliminación Exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }
                        else
                        {
                            // Si no hay una edición seleccionada, elimina todo el festival
                            festivales.Remove(festivalSeleccionado);

                            // Actualiza la lista de festivales en el ListBox
                            FestivalLstB.ItemsSource = festivales.Select(f => f.Nombre).ToList();
                            EdicionLstB.ItemsSource = null; // Limpia la lista de ediciones
                            MessageBox.Show($"Festival {nombreFestival} eliminado correctamente.", "Eliminación Exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Selecciona un festival o edición para eliminar.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private bool ControlErroresFestival()
        {
            bool sinErrores = true;

            // Validar el campo txtNombre
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {

                sinErrores = false;
                // Crear el ToolTip solo si no se ha creado antes o si es necesario actualizarlo

                txtNombre.ToolTip = this.createToolTip("⚠ El nombre es obligatorio.", txtNombre);
            }
            else
            {
                if (txtNombre.Text.Length < 2)
                {
                    sinErrores = false;
                    txtNombre.ToolTip = this.createToolTip("⚠ El nombre debe tener al menos 2 caracteres.", txtNombre);
                    return sinErrores;
                }
                if (tieneNumeros(txtNombre.Text))
                {
                    sinErrores = false;
                    txtNombre.ToolTip = this.createToolTip("⚠ El nombre no puede contener números.", txtNombre);
                }
            }
            return sinErrores;
        }

        private bool ControlErroresGrupo()
        {
            bool sinErrores = true;

            if (tieneCaracteresInvalidos(txtBoxCache.Text)) // Cache solo puede ser decimal
            {
                sinErrores = false;
                txtBoxCache.ToolTip = createToolTip("⚠ Este campo solo acepta numeros decimales para un precio", txtBoxCache);
            }

            // Expresión regular para el formato hh:mm
            if (!Regex.IsMatch(txtBoxHora.Text, @"^([01]?[0-9]|2[0-3]):([0-5]?[0-9])$")) // Comprobar formato de la hora
            {
                sinErrores = false;
                txtBoxHora.ToolTip = createToolTip("⚠ La hora debe tener el formato hh:mm", txtBoxHora);
            }

            DateTime dia;
            DateTime.TryParse(dpDia.Text, out dia);
            var edicion = ObtenerEdicionSeleccionada();
            DateTime inicio = edicion.FechaInicio;
            DateTime fin = edicion.FechaFin;

            if (dia < inicio || dia > fin)
            {
                sinErrores = false;
                dpDia.ToolTip = createToolTip("⚠ El día debe de estar entre el inicio y el fin de la edición", dpDia);
            }

            return sinErrores;
        }
        private static bool tieneCaracteresInvalidos(string input)
        {
            // Expresión regular: permite un número decimal seguido opcionalmente por un símbolo de moneda (€ £ $)
            string patron = @"^[0-9]+([.,][0-9]{1,2})? ?[€£$]?$";

            return !Regex.IsMatch(input, patron);
        }

        private bool ControlErroresArtista()
        {
            bool sinErrores = true;

            if (tieneNumeros(txtBoxNombreReal.Text))
            {
                sinErrores = false;
                txtBoxNombreReal.ToolTip = createToolTip("⚠ El nombre real no puede contener números.", txtBoxNombreReal);
            }

            if (!numeroTelf(txtBoxNumeroTelf.Text))
            {
                sinErrores = false;
                txtBoxNumeroTelf.ToolTip = createToolTip("⚠ El numero de telefono debe de contener nueve números", txtBoxNumeroTelf);
            }

            if (!txtBoxCorreo.Text.Contains('@') || !txtBoxCorreo.Text.Contains('.'))
            {
                sinErrores = false;
                txtBoxCorreo.ToolTip = createToolTip("⚠ El formato del correo es incorrecto", txtBoxCorreo);
            }

            return sinErrores;
        }

        private bool numeroTelf(string text)
        {
            return Regex.IsMatch(text, @"^\d{9}$");
        }

        private bool ControlErroresEscenario()
        {
            bool sinErrores = true;

            if (!string.IsNullOrEmpty(txtBoxAforoEsc.Text))
            {
                if (ContieneSoloNumeros(txtBoxAforoEsc.Text))
                {
                    sinErrores = false;
                    txtBoxAforoEsc.ToolTip = createToolTip("⚠ El aforo es la cantidad de personas que admite dicho escenario.", txtBoxAforoEsc);
                }

                if (!tieneNumeros(txtBoxAforoEsc.Text))
                {
                    sinErrores = false;
                    txtBoxAforoEsc.ToolTip = createToolTip("⚠ El aforo es la cantidad de personas que admite dicho escenario.", txtBoxAforoEsc);
                }
            }

            return sinErrores;
        }

        private ToolTip createToolTip(string message, UIElement control)
        {
            ToolTip toolTip = new ToolTip
            {
                Content = this.CreateCustomToolTip(message),
                PlacementTarget = control, // Asociar el ToolTip al TextBox
                Placement = System.Windows.Controls.Primitives.PlacementMode.Top, // Mostrar arriba
                Background = Brushes.LightPink,
                Foreground = Brushes.DarkRed,
                BorderBrush = Brushes.Red,
                BorderThickness = new Thickness(1),
                IsOpen = true // Mostrar el ToolTip
            };

            this.toolTipActivos.Add(toolTip);
            // control.BorderBrush = Brushes.Red;

            return toolTip;
        }

        private UIElement CreateCustomToolTip(string message)
        {
            // Crear un StackPanel para el contenido del ToolTip
            StackPanel stackPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Background = Brushes.LightPink
            };

            // Crear un TextBlock para mostrar el mensaje
            TextBlock textBlock = new TextBlock
            {
                Text = message,
                VerticalAlignment = VerticalAlignment.Center
            };

            // Añadir el texto y el botón al StackPanel
            stackPanel.Children.Add(textBlock);

            return stackPanel;
        }

        private void EliminarArtista()
        {
            try
            {
                // Verificar que se haya seleccionado un festival
                if (FestivalLstB.SelectedItem == null || EdicionLstB.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un festival y una edicion para eliminar un artista.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Obtener el festival seleccionado
                string nombreFestival = FestivalLstB.SelectedItem.ToString();
                var festivalSeleccionado = festivales.FirstOrDefault(f => f.Nombre == nombreFestival);

                if (festivalSeleccionado == null)
                {
                    MessageBox.Show("El festival seleccionado no existe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Verificar si también se seleccionó una edición
                if (EdicionLstB.SelectedItem != null)
                {
                    string anioEdicion = EdicionLstB.SelectedItem.ToString();
                    var edicion = festivalSeleccionado.Ediciones.FirstOrDefault(e => e.Anio == anioEdicion);

                    if (edicion == null)
                    {
                        MessageBox.Show("La edición seleccionada no existe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    var artista = lstBoxArtistas.SelectedItem != null
                        ? edicion.Grupos.FirstOrDefault(a => a.Nombre == lstBoxArtistas.SelectedItem.ToString())
                        : null;

                    if (artista == null)
                    {
                        MessageBox.Show("El artista seleccionado no existe o no se ha seleccionado ninguno.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    // Eliminar el artista

                    edicion.Grupos.Remove(artista);
                    lstBoxArtistas.ItemsSource = null;
                    lstBoxArtistas.ItemsSource = edicionSeleccionada.Grupos.Select(a => a.Nombre).OrderBy(nombre => nombre).ToList();
                    LimpiarArtista();

                    MessageBox.Show("Artista eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                }
                else
                {
                    if (ControlErroresFestival())
                    {
                        // Modificar solo la información del festival
                        ModificarFestival(festivalSeleccionado);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EliminarEscenario()
        {
            try
            {
                // Verificar que se haya seleccionado un festival
                if (FestivalLstB.SelectedItem == null || EdicionLstB.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un festival y una edicion para eliminar un escenario.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Obtener el festival seleccionado
                string nombreFestival = FestivalLstB.SelectedItem.ToString();
                var festivalSeleccionado = festivales.FirstOrDefault(f => f.Nombre == nombreFestival);

                if (festivalSeleccionado == null)
                {
                    MessageBox.Show("El festival seleccionado no existe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Verificar si también se seleccionó una edición
                if (EdicionLstB.SelectedItem != null)
                {
                    string anioEdicion = EdicionLstB.SelectedItem.ToString();
                    var edicion = festivalSeleccionado.Ediciones.FirstOrDefault(e => e.Anio == anioEdicion);

                    if (edicion == null)
                    {
                        MessageBox.Show("La edición seleccionada no existe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    var escenario = lstBoxEscenarios.SelectedItem != null
                        ? edicion.Escenarios.FirstOrDefault(esc => esc.Nombre == lstBoxEscenarios.SelectedItem.ToString())
                        : null;

                    if (escenario == null)
                    {
                        MessageBox.Show("El escenario seleccionado no existe o no se ha seleccionado ninguno.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    // Eliminar el escenario

                    edicion.Escenarios.Remove(escenario);
                    lstBoxEscenarios.ItemsSource = null;
                    lstBoxEscenarios.ItemsSource = edicionSeleccionada.Escenarios.Where(esc => !string.IsNullOrEmpty(esc.Nombre)).Select(esc => esc.Nombre).OrderBy(nombre => nombre).ToList();

                    LimpiarEscenario();

                    MessageBox.Show("Escenario eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                }
                else
                {
                    if (ControlErroresFestival())
                    {
                        // Modificar solo la información del festival
                        ModificarFestival(festivalSeleccionado);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void InsertarBtn_Click(object sender, RoutedEventArgs e)
        {
            int selectedTab = MainTabControl.SelectedIndex;

            switch (selectedTab)
            {
                case 0:
                    this.InsertarFestival();
                    break;
                case 1:
                    this.InsertarArtista();
                    break;
                case 2:
                    this.InsertarEscenario();
                    break;
            }

        }

        private void InsertarFestival()
        {
            try
            {
                if (ControlErroresFestival())
                {
                    string festivalNombre = txtNombre.Text;
                    string anioEdicion = dpFechaInicio.SelectedDate?.Year.ToString();

                    if (FestivalYaExiste(festivalNombre) && anioEdicion != null)
                    {
                        // Añadir nueva edición si el festival ya existe
                        AgregarEdicionAFestival(festivalNombre, anioEdicion);
                    }
                    else
                    {
                        CrearNuevoFestival();
                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al insertar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void InsertarArtista()
        {

            try
            {
                // Comprobar si hay un festival y edición seleccionados
                if (FestivalLstB.SelectedItem == null || EdicionLstB.SelectedItem == null)
                {
                    MessageBox.Show("Por favor, selecciona un festival y una edición para el artista.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // Validar entrada del usuario
                if (!ValidarEntradaArtista())
                {
                    MessageBox.Show("Por favor, completa todos los campos antes de insertar.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string artistaNombre = txtBoxNombre.Text;
                string anioEdicion = dpFechaInicio.SelectedDate?.Year.ToString();

                if (ArtistaYaExiste(artistaNombre))
                {
                    MessageBox.Show("Este artista ya existe. Por favor, cambie el nombre o pulse modificar si quiere cambiarlo", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                else
                {
                    if (ControlErroresGrupo())
                    {
                        CrearNuevoArtista(FestivalLstB.SelectedItem.ToString(), EdicionLstB.SelectedItem.ToString());
                        lstBoxArtistas.ItemsSource = edicionSeleccionada != null
                            ? edicionSeleccionada.Grupos
                                .Select(g => g.Nombre) // Selecciona los nombres de los grupos/artistas
                                .OrderBy(nombre => nombre) // Ordena alfabéticamente
                                .ToList() // Convierte la lista a una lista para asignarla al ItemsSource
                            : new List<string>(); // Si no hay edición seleccionada, el ListBox estará vacío.
                        MessageBox.Show("Grupo añadido correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al insertar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void InsertarEscenario()
        {

            try
            {
                // Comprobar si hay un festival y edición seleccionados
                if (FestivalLstB.SelectedItem == null || EdicionLstB.SelectedItem == null)
                {
                    MessageBox.Show("Por favor, selecciona un festival y una edición para el escenario.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // Validar entrada del usuario
                if (!ValidarEntradaEscenario())
                {
                    txtBoxNombreEsc.ToolTip = createToolTip("El nombre s obligatorio", txtBoxNombreEsc);
                }
                else
                {
                    string escenarioNombre = txtBoxNombreEsc.Text;
                    string anioEdicion = dpFechaInicio.SelectedDate?.Year.ToString();

                    if (EscenarioYaExiste(escenarioNombre))
                    {
                        MessageBox.Show("Este escenario ya existe. Por favor, cambie el nombre o pulse modificar si quiere cambiarlo", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    else
                    {
                        if (ControlErroresEscenario())
                        {
                            Escenario escenario = CrearNuevoEscenario(FestivalLstB.SelectedItem.ToString(), EdicionLstB.SelectedItem.ToString());

                            lstBoxEscenarios.ItemsSource = edicionSeleccionada != null
                                ? edicionSeleccionada.Escenarios
                                    .Where(esc => !string.IsNullOrEmpty(esc.Nombre)) // Aseguramos que solo se seleccionen escenarios válidos
                                    .Select(esc => esc.Nombre) // Seleccionamos el nombre de cada escenario
                                    .OrderBy(nombre => nombre) // Ordena los escenarios alfabéticamente
                                    .Distinct() // Eliminamos posibles duplicados
                                    .ToList()
                                : new List<string>(); // Si no hay edición seleccionada, el ListBox estará vacío.
                            MessageBox.Show("Escenario añadido correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                        }

                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al insertar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private Escenario CrearNuevoEscenario(string festival, string edicion)
        {
            Escenario esc = new Escenario();
            try
            {
                
                /* usuario.Nombre = string.IsNullOrWhiteSpace(txtNombre.Text) ? null : txtNombre.Text; Comentado por no ser necesario, ya que el nombre del escenario es siempre el
                mismo, si tiene otro nombre, es porque será otro escenario*/
                esc.Nombre = string.IsNullOrWhiteSpace(txtBoxNombreEsc.Text) ? null : txtBoxNombreEsc.Text;
                esc.Aforo = int.TryParse(txtBoxAforoEsc.Text, out var aforo) ? aforo : 0;
                esc.Ubicacion = string.IsNullOrWhiteSpace(txtBoxUbicaciónEsc.Text) ? null : txtBoxUbicaciónEsc.Text;

                // Añadir escenario
                festivales.FirstOrDefault(f => f.Nombre == festival)?.Ediciones.FirstOrDefault(e => e.Anio == edicion).Escenarios.Add(esc);
                festivales.FirstOrDefault(f => f.Nombre == festival)?.Ediciones.FirstOrDefault(e => e.Anio == edicion).Escenarios.RemoveAll(es => string.IsNullOrWhiteSpace(es.Nombre));
            }
            catch
            {

            }
            return esc;
        }

        private bool ValidarEntradaFestival()
        {
            return !string.IsNullOrEmpty(txtNombre.Text);
        }

        private bool ValidarEntradaArtista()
        {
            return !string.IsNullOrEmpty(txtBoxNombre.Text);
        }

        private bool ValidarEntradaEscenario()
        {
            return !string.IsNullOrEmpty(txtBoxNombreEsc.Text);
        }

        private bool FestivalYaExiste(string nombreFestival)
        {
            return festivales.Any(f => f.Nombre == nombreFestival);
        }

        private bool ArtistaYaExiste(string nombreArtista)
        {
            return festivales.Any(f =>
                    f.Ediciones.Any(e =>
                    e.Grupos.Any(artista => artista.Nombre == nombreArtista)));
        }

        private bool EscenarioYaExiste(string nombreEscenario)
        {
            return festivales.Any(f =>
                    f.Ediciones.Any(e =>
                    e.Escenarios.Any(escenario => escenario.Nombre == nombreEscenario)));
        }

        private void AgregarEdicionAFestival(string nombreFestival, string anioEdicion)
        {
            var festival = festivales.FirstOrDefault(f => f.Nombre == nombreFestival);
            if (festival == null) return;

            if (festival.Ediciones.Any(e => e.Anio == anioEdicion))
            {
                MessageBox.Show($"El festival '{nombreFestival}' ya tiene una edición registrada para el año {anioEdicion}.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Crear y añadir nueva edición
            var nuevaEdicion = CrearEdicionDesdeFormulario();
            festival.Ediciones.Add(nuevaEdicion);

            // Actualizar ListBox si es el festival seleccionado
            if (FestivalLstB.SelectedItem?.ToString() == nombreFestival)
            {
                EdicionLstB.ItemsSource = festival.Ediciones.Select(e => e.Anio).ToList();
            }

            MessageBox.Show($"Edición del año {anioEdicion} añadida correctamente al festival '{nombreFestival}'.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CrearNuevoFestival()
        {
            
            Festival nuevoFestival = new Festival();

            nuevoFestival.Nombre = string.IsNullOrWhiteSpace(txtNombre.Text) ? null : txtNombre.Text;
            nuevoFestival.Ubicacion = string.IsNullOrWhiteSpace(txtUbicacion.Text) ? null : txtUbicacion.Text;
            nuevoFestival.Ediciones = new List<Edicion>
            {
                CrearEdicionDesdeFormulario()
            };

            festivales.Add(nuevoFestival);

            // Actualizar ListBox de festivales
            FestivalLstB.ItemsSource = festivales.Select(f => f.Nombre).ToList();

            MessageBox.Show($"Festival '{nuevoFestival.Nombre}' añadido correctamente con su primera edición.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CrearNuevoArtista(string festival, string edicion)
        {
            try
            {
                Grupo grupo = new Grupo();
                // usuario.Nombre = string.IsNullOrWhiteSpace(txtNombre.Text) ? null : txtNombre.Text;
                grupo.Nombre = string.IsNullOrWhiteSpace(txtBoxNombre.Text) ? null : txtBoxNombre.Text;
                grupo.Genero = string.IsNullOrWhiteSpace(txtBoxGenero.Text) ? null : txtBoxGenero.Text;
                grupo.Biografia = string.IsNullOrWhiteSpace(txtBoxBiografia.Text) ? null : txtBoxBiografia.Text;
                grupo.Contacto = string.IsNullOrWhiteSpace(txtBoxContacto.Text) ? null : txtBoxContacto.Text;
                if (decimal.TryParse(txtBoxCache.Text, out decimal cache))
                {
                    grupo.Cache = cache;
                }
                grupo.Escenario = string.IsNullOrWhiteSpace(cmBoxEscenario.SelectedItem.ToString()) ? null : cmBoxEscenario.SelectedItem.ToString();
                if (DateTime.TryParse(dpDia.Text, out DateTime dia))
                {
                    grupo.Dia = dia;
                }
                grupo.Hora = string.IsNullOrWhiteSpace(txtBoxHora.Text) ? null : txtBoxHora.Text;
                grupo.Estado = "";
                grupo.Alojamiento = string.IsNullOrWhiteSpace(txtBoxAlojamiento.Text) ? null : txtBoxAlojamiento.Text;
                grupo.Peticiones = string.IsNullOrWhiteSpace(txtBoxPeticiones.Text) ? null : txtBoxPeticiones.Text;


                if (rbConfirmado.IsChecked == true)
                {
                    grupo.Estado = "Confirmado";
                }
                else if (rbCanceladoArtis.IsChecked == true)
                {
                    grupo.Estado = "Cancelado";
                }
                // Añadir artista
                festivales.FirstOrDefault(f => f.Nombre == festival)?.Ediciones.FirstOrDefault(e => e.Anio == edicion).Grupos.Add(grupo);
            }
            catch
            {

            }

        }

        private Edicion CrearEdicionDesdeFormulario()
        {
            string estado = rbPlaneado.IsChecked == true ? "Planeado" :
                            rbPasado.IsChecked == true ? "Pasado" :
                            "Cancelado";
            Edicion edicion = new Edicion();
            edicion.Anio = string.IsNullOrWhiteSpace(dpFechaInicio.SelectedDate?.Year.ToString()) ? null : dpFechaInicio.SelectedDate?.Year.ToString();
            if (dpFechaInicio.SelectedDate.HasValue && DateTime.TryParse(dpFechaInicio.SelectedDate.Value.ToString(), out DateTime fechaInicio))
            {
                edicion.FechaInicio = fechaInicio;
            }

            if (dpFechaFin.SelectedDate.HasValue && DateTime.TryParse(dpFechaFin.SelectedDate.Value.ToString(), out DateTime fechaFin))
            {
                edicion.FechaFin = fechaFin;
            }

            edicion.Estado = estado;
            if (decimal.TryParse(txtPrecioEntradaVIP.Text, out decimal vip))
            {
                edicion.PrecioVIP = vip;
            }
            else
            {
                edicion.PrecioVIP = 0;
            }
            if (decimal.TryParse(txtPrecioEntradaNormal.Text, out decimal normal))
            {
                edicion.PrecioNormal = normal;
            }
            else
            {
                edicion.PrecioNormal = 0;
            }
            edicion.Galeria = new List<string>();

            return edicion;
        }

        private void ModificarBtn_Click(object sender, RoutedEventArgs r)
        {
            int selectedTab = MainTabControl.SelectedIndex;

            AvisoModificacion aviso = new AvisoModificacion();
            aviso.ShowDialog();

            if (aviso.Confirmar)
            {
                // Comprobar en qué pestaña se encuentra el usuario
                switch (selectedTab)
                {
                    case 0:
                        this.ModificarFestival();
                        break;
                    case 1:
                        this.ModificarArtista();
                        break;
                    case 2:
                        this.ModificarEscenario();
                        break;
                }
            }

        }

        private void ModificarFestival()
        {
            try
            {
                // Verificar que se haya seleccionado un festival
                if (FestivalLstB.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un festival para modificar.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Obtener el festival seleccionado
                string nombreFestival = FestivalLstB.SelectedItem.ToString();
                var festivalSeleccionado = festivales.FirstOrDefault(f => f.Nombre == nombreFestival);

                if (festivalSeleccionado == null)
                {
                    MessageBox.Show("El festival seleccionado no existe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (ControlErroresFestival())
                {
                    // Verificar si también se seleccionó una edición
                    if (EdicionLstB.SelectedItem != null)
                    {
                        string anioEdicion = EdicionLstB.SelectedItem.ToString();

                        if (festivalSeleccionado.Ediciones.FirstOrDefault(e => e.Anio == anioEdicion) == null)
                        {
                            MessageBox.Show("La edición seleccionada no existe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        // Modificar la edición
                        ModificarEdicion(festivalSeleccionado, festivalSeleccionado.Ediciones.FirstOrDefault(e => e.Anio == anioEdicion));
                        EdicionLstB.ItemsSource = festivalSeleccionado.Ediciones.Select(e => e.Anio).ToList();
                    }
                    else
                    {
                        if (ControlErroresFestival())
                        {
                            // Modificar solo la información del festival
                            ModificarFestival(festivalSeleccionado);
                            FestivalLstB.ItemsSource = festivales.Select(f => f.Nombre).ToList();
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void ModificarArtista()
        {
            try
            {
                // Verificar que se haya seleccionado un festival
                if (FestivalLstB.SelectedItem == null || EdicionLstB.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un festival y una edicion para modificar un artista.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Obtener el festival seleccionado
                string nombreFestival = FestivalLstB.SelectedItem.ToString();
                var festivalSeleccionado = festivales.FirstOrDefault(f => f.Nombre == nombreFestival);

                if (festivalSeleccionado == null)
                {
                    MessageBox.Show("El festival seleccionado no existe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Verificar si también se seleccionó una edición
                if (EdicionLstB.SelectedItem != null)
                {
                    string anioEdicion = EdicionLstB.SelectedItem.ToString();
                    var edicion = festivalSeleccionado.Ediciones.FirstOrDefault(e => e.Anio == anioEdicion);

                    // COmprobar si la edición es null
                    if (edicion == null)
                    {
                        MessageBox.Show("La edición seleccionada no existe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    var grupo = lstBoxArtistas.SelectedItem != null
                        ? edicion.Grupos.FirstOrDefault(a => a.Nombre == lstBoxArtistas.SelectedItem.ToString())
                        : null;

                    if (grupo == null)
                    {
                        MessageBox.Show("El artista seleccionado no existe o no se ha seleccionado ninguno.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    if (ControlErroresGrupo())
                    {
                        // Modificar el artista
                        grupo.Nombre = txtBoxNombre.Text;
                        grupo.Genero = txtBoxGenero.Text;
                        grupo.Biografia = txtBoxBiografia.Text;
                        grupo.Contacto = txtBoxContacto.Text;
                        decimal cacheEnMonedaSeleccionada = decimal.Parse(txtBoxCache.Text.Replace(simboloMonedaC, "").Trim());
                        grupo.Cache = cacheEnMonedaSeleccionada / tasaConversionC;
                        grupo.Escenario = cmBoxEscenario.SelectedItem.ToString();
                        grupo.Dia = DateTime.Parse(dpDia.Text);
                        grupo.Hora = txtBoxHora.Text;
                        grupo.Estado = "";
                        grupo.Alojamiento = txtBoxAlojamiento.Text;

                        ComprobarCambiosRRSSGrupo(grupo);

                        if (rbConfirmado.IsChecked == true)
                        {
                            grupo.Estado = "Confirmado";
                        }
                        else if (rbCanceladoArtis.IsChecked == true)
                        {
                            grupo.Estado = "Cancelado";
                        }

                        lstBoxArtistas.ItemsSource = null;
                        var festival = festivales.FirstOrDefault(f => f.Nombre.Equals(FestivalLstB.SelectedItem.ToString()));
                        var edicionSeleccionada = festival.Ediciones.FirstOrDefault(ed => ed.Anio.Equals(EdicionLstB.SelectedItem.ToString()));
                        lstBoxArtistas.ItemsSource =edicionSeleccionada.Grupos.Select(g => g.Nombre).ToList();
                        if (webOficialChanged)
                        {
                            webOficialChanged = false;
                            grupo.Web = webOficial;
                            hlWeb.NavigateUri = new Uri(webOficial);
                        }
                        txtBoxModWeb.Text = "Introduce una web y pulsa el botón a la derecha para modificarla";

                        MessageBox.Show("Información del artista modificada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    if (ControlErroresFestival())
                    {
                        // Modificar solo la información del festival
                        ModificarFestival(festivalSeleccionado);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ComprobarCambiosRRSSGrupo(Grupo grupo)
        {
            if (ytChangedG)
            {
                ytChangedG = false;
                grupo.ytLink = ytGrupo;
            }
            if (igChangedG)
            {
                igChangedG = false;
                grupo.igLink = igGrupo;
            }
            if (xChangedG)
            {
                xChangedG = false;
                grupo.xLink = xGrupo;
            }
            rrssSelectedGrupo = string.Empty;
        }

        private void ModificarEscenario()
        {
            try
            {
                // Verificar que se haya seleccionado un festival
                if (FestivalLstB.SelectedItem == null || EdicionLstB.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un festival y una edicion para modificar un escenario.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Obtener el festival seleccionado
                string nombreFestival = FestivalLstB.SelectedItem.ToString();
                var festivalSeleccionado = festivales.FirstOrDefault(f => f.Nombre == nombreFestival);

                if (festivalSeleccionado == null)
                {
                    MessageBox.Show("El festival seleccionado no existe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Verificar si también se seleccionó una edición
                if (EdicionLstB.SelectedItem != null)
                {
                    string anioEdicion = EdicionLstB.SelectedItem.ToString();
                    var edicion = festivalSeleccionado.Ediciones.FirstOrDefault(e => e.Anio == anioEdicion);

                    // Comprobar si la edición es null
                    if (edicion == null)
                    {
                        MessageBox.Show("La edición seleccionada no existe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    var escenari = lstBoxEscenarios.SelectedItem != null
                            ? edicion.Escenarios.Where(esc => !string.IsNullOrEmpty(esc.Nombre)).FirstOrDefault(esc => esc.Nombre == lstBoxEscenarios.SelectedItem.ToString())
                            : null;

                    if (escenari == null)
                    {
                        MessageBox.Show("El escenario seleccionado no existe o no se ha seleccionado ninguno.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }


                    // Validar que el aforo sea numérico
                    if (ControlErroresEscenario())
                    {
                        // Modificar el escenario
                        escenari.Aforo = int.Parse(txtBoxAforoEsc.Text);
                        escenari.Ubicacion = txtBoxUbicaciónEsc.Text;
                        if (mapaChanged)
                        {
                            mapaChanged = false;
                            festivalSeleccionado.mapaLink = mapa;
                            txtBoxModMapa.Text = "Introduzca una url y pulse el botón a la derecha para modificar";
                        }
                        // Actualizar la lista de escenarios en la interfaz
                        lstBoxEscenarios.ItemsSource = null;
                        var festival = festivales.FirstOrDefault(f => f.Nombre.Equals(FestivalLstB.SelectedItem.ToString()));
                        var edicionSeleccionada = festivalSeleccionado.Ediciones.FirstOrDefault(ed => ed.Anio.Equals(EdicionLstB.SelectedItem.ToString()));
                        lstBoxEscenarios.ItemsSource = edicionSeleccionada.Escenarios
                            .Where(esc => !string.IsNullOrEmpty(esc.Nombre))
                            .Select(esc => esc.Nombre)
                            .ToList();

                        MessageBox.Show("Información del escenario modificada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                }
                else
                {
                    if (ControlErroresFestival())
                    {
                        // Modificar solo la información del festival
                        ModificarFestival(festivalSeleccionado);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ModificarFestival(Festival festival)
        {
            festival.Nombre = txtNombre.Text;
            festival.Ubicacion = txtUbicacion.Text;

            // Actualizar el ListBox de festivales si el nombre cambió
            FestivalLstB.ItemsSource = null;
            FestivalLstB.ItemsSource = festivales.Select(f => f.Nombre).ToList();

            MessageBox.Show("Información del festival modificada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ModificarEdicion(Festival festival, Edicion edicion)
        {
            // Validar nueva información
            DateTime? nuevaFechaInicio = dpFechaInicio.SelectedDate;
            DateTime? nuevaFechaFin = dpFechaFin.SelectedDate;
            string nuevoEstado = rbPlaneado.IsChecked == true ? "Planeado" :
                                 rbPasado.IsChecked == true ? "Pasado" :
                                 rbCancelado.IsChecked == true ? "Cancelado" : null;

            ComprobarCambiosRRSSFestival(festival);

            if (!nuevaFechaInicio.HasValue || !nuevaFechaFin.HasValue || nuevoEstado == null)
            {
                MessageBox.Show("Completa todos los campos de la edición antes de modificar.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            festival.Ediciones.FirstOrDefault(f => f.Anio == EdicionLstB.SelectedItem.ToString()).VideoPromocional = videoPromocional;
            // Modificar la edición seleccionada
            edicion.FechaInicio = nuevaFechaInicio.Value;
            edicion.FechaFin = nuevaFechaFin.Value;
            edicion.Estado = nuevoEstado;

            if (rbVIP.IsChecked == true)
            {
                edicion.PrecioVIP = decimal.TryParse(txtPrecioEntradaVIP.Text, out decimal vip) ? vip : edicion.PrecioVIP;
            }
            else if (rbNormal.IsChecked == true)
            {
                edicion.PrecioNormal = decimal.TryParse(txtPrecioEntradaNormal.Text, out decimal normal) ? normal : edicion.PrecioNormal;
            }

            // Actualizar la lista de ediciones en el ListBox
            EdicionLstB.ItemsSource = null;
            EdicionLstB.ItemsSource = festival.Ediciones.Select(e => e.Anio).ToList();

            MessageBox.Show("Información de la edición modificada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ComprobarCambiosRRSSFestival(Festival festival)
        {
            if (ytChanged)
            {
                ytChanged = false;
                festival.ytLink = ytFestival;
            }
            if (igChanged)
            {
                igChanged = false;
                festival.igLink = igFestival;
            }
            if (xChanged)
            {
                xChanged = false;
                festival.xLink = xFestival;
            }
            rrssSelected = string.Empty;
        }
        private void MostrarPatrocinadores(List<string> patrocinadores)
        {
            if (patrocinadores != null && patrocinadores.Count > 0)
            {
                PatrocinadoresControl.ItemsSource = patrocinadores;
            }
            else
            {
                PatrocinadoresControl.ItemsSource = null; // Limpia el control si no hay patrocinadores
            }
        }

        private void UsuarioBtn_Click(object sender, RoutedEventArgs e)
        {
            VentanaUsuario ventanaUsuario = new VentanaUsuario(this.correo);
            ventanaUsuario.Show();
        }
        private void CargarDatosEnDataGrid()
        {
            // Parsear el XML para obtener los grupos
            var grupos = xmlDoc.Descendants("Grupo")
                .Select(grupo => new
                {
                    Nombre = (string)grupo.Element("Nombre"),
                    Escenario = (string)grupo.Element("Escenario"),
                    Dia = DateTime.Parse((string)grupo.Element("Dia")).ToString("dd/MM/yyyy"),
                    Hora = (string)grupo.Element("Hora")
                })
                .ToList();

        }

        private void ClosePopupTimer_Tick(object sender, EventArgs e)
        {
            _closePopupTimer.Stop();
            if (!_isMouseOverPopup)
            {
                CloseAllPopups();
            }
        }

        private void Image_MouseEnter(object sender, MouseEventArgs e)
        {
            // Encuentra el Popup asociado con la imagen y lo abre
            var image = sender as Image;
            if (image != null)
            {
                var parentGrid = VisualTreeHelper.GetParent(image) as Grid;
                if (parentGrid != null)
                {
                    var popup = parentGrid.Children.OfType<Popup>().FirstOrDefault();
                    if (popup != null)
                    {
                        popup.IsOpen = true;
                    }
                }
            }
        }

        private void Image_MouseLeave(object sender, MouseEventArgs e)
        {
            // Inicia el temporizador para cerrar el Popup si el ratón no está sobre él
            _closePopupTimer.Start();
        }

        private void Popup_MouseEnter(object sender, MouseEventArgs e)
        {
            // Marca que el ratón está sobre el Popup y detiene el temporizador
            _isMouseOverPopup = true;
            _closePopupTimer.Stop();
        }

        private void Popup_MouseLeave(object sender, MouseEventArgs e)
        {
            // Marca que el ratón ha salido del Popup y activa el temporizador para cerrarlo
            _isMouseOverPopup = false;
            _closePopupTimer.Start();
        }

        private void CloseAllPopups()
        {
            // Cierra todos los popups abiertos
            foreach (var popup in FindVisualChildren<Popup>(this))
            {
                popup.IsOpen = false;
            }
        }

        // Método auxiliar para encontrar todos los Popups en el árbol visual
        public static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T t)
                    {
                        yield return t;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }


        // Evento: Se inicia el arrastre del carrusel de imágenes
        private void ImageScrollViewer_MouseDown(object sender, MouseButtonEventArgs e)
        {
            _isDragging = true;
            _startPoint = e.GetPosition(ImageScrollViewerEsc);
            _scrollStartOffset = ImageScrollViewerEsc.HorizontalOffset;
            ImageScrollViewerEsc.CaptureMouse(); // Captura el ratón
        }

        // Evento: Se realiza el arrastredel carrusel de imágenes
        private void ImageScrollViewer_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                // Calcular el desplazamiento
                Point currentPoint = e.GetPosition(ImageScrollViewerEsc);
                double delta = _startPoint.X - currentPoint.X;

                // Actualizar el desplazamiento del ScrollViewer
                ImageScrollViewerEsc.ScrollToHorizontalOffset(_scrollStartOffset + delta);
            }
        }

        // Evento: Se detiene el arrastre del carrusel de imágenes
        private void ImageScrollViewer_MouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            ImageScrollViewerEsc.ReleaseMouseCapture(); // Liberar el ratón
        }

        // Evento: Se inicia el arrastre del carrusel de imágenes
        private void ImageScrollViewerGal_MouseDown(object sender, MouseButtonEventArgs e)
        {
            _isDragging = true;
            _startPoint = e.GetPosition(ImageScrollViewerGal);
            _scrollStartOffset = ImageScrollViewerGal.HorizontalOffset;
            ImageScrollViewerGal.CaptureMouse(); // Captura el ratón
        }

        // Evento: Se realiza el arrastre del carrusel de imágenes
        private void ImageScrollViewerGal_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                // Calcular el desplazamiento
                Point currentPoint = e.GetPosition(ImageScrollViewerGal);
                double delta = _startPoint.X - currentPoint.X;

                // Actualizar el desplazamiento del ScrollViewer
                ImageScrollViewerGal.ScrollToHorizontalOffset(_scrollStartOffset + delta);
            }
        }

        // Evento: Se detiene el arrastre del carrusel de imágenes
        private void ImageScrollViewerGal_MouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            ImageScrollViewerGal.ReleaseMouseCapture(); // Liberar el ratón
        }

        private void btnCargarImagenCartel_Click(object sender, RoutedEventArgs e)
        {
            // Crear el cuadro de diálogo para seleccionar el archivo
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Todos los archivos|*.*"
            };

            // Abrir el cuadro de diálogo y verificar si se seleccionó un archivo
            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    // Obtener el nombre del archivo seleccionado
                    string fileName = Path.GetFileName(openFileDialog.FileName);

                    // Obtener la ruta base del proyecto
                    string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName; // Obtiene la raíz del proyecto

                    // Construir la ruta hacia la carpeta 'ImagesCarteles' dentro del proyecto
                    string destinationDirectory = Path.Combine(projectDirectory, "EMA\\ImagesCarteles");

                    // Verificar si la carpeta existe, si no, crearla
                    if (!Directory.Exists(destinationDirectory))
                    {
                        Directory.CreateDirectory(destinationDirectory);
                    }

                    // Ruta completa de destino
                    string destinationPath = Path.Combine(destinationDirectory, fileName);

                    // Copiar la imagen seleccionada a la carpeta de destino
                    File.Copy(openFileDialog.FileName, destinationPath, overwrite: true);

                    // Agregar la nueva imagen a la colección del carrusel
                    ImagesGaleriaCarteles.Add(destinationPath);

                    // Asignar imagen a la edición correspondiente

                    var festivalSeleccionado = festivales.FirstOrDefault(f => f.Nombre == FestivalLstB.SelectedItem as string);
                    if (festivalSeleccionado != null)
                    {
                        var listaEdiciones = festivalSeleccionado.Ediciones;
                        var edicionSeleccionada = festivalSeleccionado.Ediciones.FirstOrDefault(ed => ed.Anio == EdicionLstB.SelectedItem as string);

                        if (edicionSeleccionada != null)
                        {
                            edicionSeleccionada.Galeria.Add(destinationPath);
                            MessageBox.Show("Imagen del cartel añadida correctamente.");
                        }
                        else
                        {
                            MessageBox.Show("No se encontró la edición.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se encontró el festival.");
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar la imagen: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnCargarImagenArtista_Click(object sender, RoutedEventArgs e)
        {
            // Crear el cuadro de diálogo para seleccionar el archivo
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Todos los archivos|*.*"
            };

            // Abrir el cuadro de diálogo y verificar si se seleccionó un archivo
            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    // Obtener el nombre del archivo seleccionado
                    string fileName = Path.GetFileName(openFileDialog.FileName);

                    // Obtener la ruta base del proyecto
                    string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName; // Obtiene la raíz del proyecto

                    // Construir la ruta hacia la carpeta 'ImagesArtistas' dentro del proyecto
                    string destinationDirectory = Path.Combine(projectDirectory, "EMA\\ImagesArtistas");

                    // Verificar si la carpeta existe, si no, crearla
                    if (!Directory.Exists(destinationDirectory))
                    {
                        Directory.CreateDirectory(destinationDirectory);
                    }

                    // Ruta completa de destino
                    string destinationPath = Path.Combine(destinationDirectory, fileName);

                    // Copiar la imagen seleccionada a la carpeta de destino
                    File.Copy(openFileDialog.FileName, destinationPath, overwrite: true);

                    // Asignar imagen a la edición correspondiente

                    var festivalSeleccionado = festivales.FirstOrDefault(f => f.Nombre == FestivalLstB.SelectedItem as string);
                    if (festivalSeleccionado != null)
                    {
                        var listaEdiciones = festivalSeleccionado.Ediciones;
                        var edicionSeleccionada = festivalSeleccionado.Ediciones.FirstOrDefault(ed => ed.Anio == EdicionLstB.SelectedItem as string);

                        if (edicionSeleccionada != null)
                        {
                            var grupo = edicionSeleccionada.Grupos.FirstOrDefault(g => g.Nombre.Equals(lstBoxArtistas.SelectedItem.ToString()));
                            if (grupo != null)
                            {
                                var artista = grupo.Artistas.FirstOrDefault(a => a.NombreReal.Equals(cmBoxArtistas.SelectedItem.ToString()));
                                if (artista != null)
                                {
                                    artista.ImagenRuta = $"EMA/ImagesArtistas/{fileName}";
                                    edicionSeleccionada.Galeria.Add(destinationPath);
                                    btnCargarImagenArtista.Visibility = Visibility.Collapsed;
                                    artista.ImagenRuta = destinationPath.ToString();

                                    try
                                    {
                                        BitmapImage bitmap = new BitmapImage();
                                        bitmap.BeginInit();
                                        bitmap.UriSource = new Uri(artista.ImagenRuta, UriKind.Absolute);
                                        bitmap.EndInit();
                                        imgArtista.Source = bitmap;
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show($"Error al cargar la imagen: {ex.Message}");
                                    }
                                    imgArtista.Visibility = Visibility.Visible;
                                    MessageBox.Show("Imagen del artista añadida correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                                }
                                else
                                {
                                    MessageBox.Show($"No hay ningún artista seleccionado", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show($"No hay ningún grupo seleccionado", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show($"No hay ninguna edición seleccionada", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show($"No hay ningún festival seleccionado", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar la imagen: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private bool tieneNumeros(string cadena)
        {
            return cadena.Any(char.IsDigit);
        }

        private static bool tieneLetras(string input)
        {
            // Expresión regular: permite solo números, puntos y comas
            string patron = @"^[0-9.,]+$";

            return !Regex.IsMatch(input, patron);
        }

        public bool ContieneSoloNumeros(string input)
        {
            // Verifica si el string contiene solo números (0-9)
            return !input.All(char.IsDigit);
        }

        private void lstBArtistas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstBoxArtistas.SelectedItem != null)
            {
                LimpiarArtista();
                // Obtener el nombre del artista seleccionado
                string nombreGrupo = lstBoxArtistas.SelectedItem.ToString();

                // Buscar al artista en la lista de artistas de la edición seleccionada
                var edicionSeleccionada = ObtenerEdicionSeleccionada();
                var grupoSeleccionado = edicionSeleccionada?.Grupos.FirstOrDefault(g => g.Nombre.Equals(nombreGrupo));

                if (grupoSeleccionado != null)
                {
                    // MessageBox.Show(grupoSeleccionado?.Escenario.Nombre);
                    // Mostrar los datos del artista en los controles correspondientes
                    txtBoxNombre.Text = grupoSeleccionado?.Nombre;
                    txtBoxGenero.Text = grupoSeleccionado?.Genero;
                    txtBoxBiografia.Text = grupoSeleccionado?.Biografia;
                    txtBoxContacto.Text = grupoSeleccionado?.Contacto;
                    txtBoxCache.Text = grupoSeleccionado?.Cache.ToString();
                    // Convertir el cache al valor correspondiente
                    txtBoxCache.Text = $"{(grupoSeleccionado.Cache * tasaConversionC):F2} {simboloMonedaC}";

                    cmBoxEscenario.SelectedItem = grupoSeleccionado?.Escenario;
                    dpDia.Text = grupoSeleccionado.Dia.ToString();
                    txtBoxHora.Text = grupoSeleccionado?.Hora;
                    if (grupoSeleccionado.Estado == "Confirmado")
                    {
                        rbConfirmado.IsChecked = true;
                    }
                    else if (grupoSeleccionado.Estado == "Cancelado")
                    {
                        rbCanceladoArtis.IsChecked = true;
                    }
                    else
                    {
                        rbConfirmado.IsChecked = false;
                        rbCanceladoArtis.IsChecked = false;
                    }
                    txtBoxAlojamiento.Text = grupoSeleccionado?.Alojamiento;
                    txtBoxPeticiones.Text = grupoSeleccionado?.Peticiones;

                    List<Artista> artistas = grupoSeleccionado.Artistas;
                    cmBoxArtistas.ItemsSource = (artistas?.Select(a => a.NombreReal).ToList()) ?? new List<string>();
                    imgArtista.Source = null;
                    txtBoxNombreReal.Text = string.Empty;
                    if (grupoSeleccionado.Web != null)
                    {
                        hlWeb.NavigateUri = new Uri(grupoSeleccionado.Web);
                    }
                    txtBoxModWeb.Text = "Introduce una web y pulsa el botón a la derecha para modificarla";
                    edicionSeleccionada.Escenarios.RemoveAll(es => string.IsNullOrWhiteSpace(es.Nombre));
                    cmBoxEscenario.ItemsSource = edicionSeleccionada.Escenarios.Select(es => es.Nombre).ToList();
                }
                else
                {
                    LimpiarArtista();
                }
            }
            else
            {
                LimpiarTodosLosCampos();
            }

        }

        private void ActualizarCache()
        {
            if (lstBoxArtistas.SelectedItem != null)
            {
                string nombreGrupo = lstBoxArtistas.SelectedItem.ToString();
                var edicionSeleccionada = ObtenerEdicionSeleccionada();
                var grupoSeleccionado = edicionSeleccionada?.Grupos.FirstOrDefault(g => g.Nombre.Equals(nombreGrupo));

                if (grupoSeleccionado != null)
                {
                    // Convertir el valor de Cache al valor en la moneda seleccionada
                    decimal cacheConvertido = grupoSeleccionado.Cache * tasaConversionC;

                    // Mostrar el valor convertido en el TextBox con el símbolo de moneda
                    txtBoxCache.Text = $"{cacheConvertido:F2} {simboloMonedaC}";
                }
            }
        }


        private Edicion ObtenerEdicionSeleccionada()
        {
            if (FestivalLstB.SelectedItem != null && EdicionLstB.SelectedItem != null)
            {
                string nombreFestival = FestivalLstB.SelectedItem.ToString();
                string anioEdicion = EdicionLstB.SelectedItem.ToString();

                var festivalSeleccionado = festivales.FirstOrDefault(f => f.Nombre == nombreFestival);
                return festivalSeleccionado?.Ediciones.FirstOrDefault(ed => ed.Anio == anioEdicion);
            }
            return null;
        }

        private void LimpiarArtista()
        {
            txtBoxNombre.Text = string.Empty;
            txtBoxGenero.Text = string.Empty;
            txtBoxBiografia.Text = string.Empty;
            txtBoxContacto.Text = string.Empty;
            txtBoxCache.Text = string.Empty;
            cmBoxEscenario.SelectedItem = null;
            dpDia.Text = string.Empty;
            txtBoxHora.Text = string.Empty;
            rbConfirmado.IsChecked = false;
            rbCanceladoArtis.IsChecked = false;
            cmBoxArtistas.ItemsSource = null;
            txtBoxDireccion.Text = string.Empty;
            txtBoxNumeroTelf.Text = string.Empty;
            txtBoxCorreo.Text = string.Empty;
            txtBoxAlojamiento.Text = string.Empty;
        }

        private void lstBEscenarios_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstBoxEscenarios.SelectedItem != null)
            {

                // Obtener el nombre del escenario seleccionado
                string nombreEscenario = lstBoxEscenarios.SelectedItem.ToString();

                // Buscar el escenario en la lista de escenarios de la edición seleccionada
                var edicionSeleccionada = ObtenerEdicionSeleccionada();
                var escenarioSeleccionado = edicionSeleccionada?.Escenarios.FirstOrDefault(a => a.Nombre == nombreEscenario);

                if (escenarioSeleccionado != null || edicionSeleccionada != null)
                {
                    // Mostrar detalles del escenario en los controles de texto
                    txtBoxNombreEsc.Text = escenarioSeleccionado.Nombre;
                    txtBoxAforoEsc.Text = escenarioSeleccionado.Aforo.ToString();
                    txtBoxUbicaciónEsc.Text = escenarioSeleccionado.Ubicacion;
                    string clave = $"{edicionSeleccionada.Anio}_{nombreEscenario}";

                    // Cargar datos guardados si existen
                    if (datosGuardados.ContainsKey(clave))
                    {
                        EscenariosFiltrados.Clear();
                        foreach (var grupo in datosGuardados[clave])
                        {
                            EscenariosFiltrados.Add(grupo);
                        }
                    }
                    else
                    {
                        // Filtrar grupos de la edición seleccionada y asociados al escenario seleccionado
                        var grupos = xmlDoc.Descendants("Edicion")
                            .Where(edicion => (string)edicion.Element("Anio") == edicionSeleccionada.Anio)
                            .Descendants("Grupo")
                            .Where(grupo => (string)grupo.Element("Escenario") == nombreEscenario)
                            .Select(grupo => new Escenario
                            {
                                Grupo = (string)grupo.Element("Nombre"),
                                Dia = (DateTime)grupo.Element("Dia"),
                                Hora = (string)grupo.Element("Hora")
                            });

                        // Actualizar la colección observable
                        EscenariosFiltrados.Clear();
                        foreach (var grupo in grupos)
                        {
                            EscenariosFiltrados.Add(grupo);
                        }

                        // Guardar los datos iniciales en el diccionario
                        datosGuardados[clave] = EscenariosFiltrados.ToList();
                    }
                }
                else
                {
                    LimpiarEscenario();
                    EscenariosFiltrados.Clear(); // Limpiar el DataGrid si no se encuentra el escenario
                }
                // Cargar imágenes del escenario si existen
                rutasImagenes = edicionSeleccionada?.ImgEscP;
                    if (rutasImagenes != null && rutasImagenes.Count > 0)
                    {
                        CargarImagesEsce(rutasImagenes);
                    }
                    else
                    {
                        ImagesEsc.Clear(); // Limpia el carrusel si no hay imágenes
                    }
                }
            else
            {
                LimpiarTodosLosCampos();
            }
        }

        private void dgEscenarios_PreviewMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Obtener el origen del clic
            var originalSource = e.OriginalSource as DependencyObject;

            // Verificar si el clic ocurrió en la cabecera
            while (originalSource != null && !(originalSource is DataGridColumnHeader))
            {
                originalSource = VisualTreeHelper.GetParent(originalSource);
            }

            // Si el clic no es en la cabecera, cancelar el evento
            if (originalSource == null)
            {
                e.Handled = true; // Cancelar el clic en filas o celdas
            }
        }

        private void LimpiarEscenario()
        {
            txtBoxNombreEsc.Text = string.Empty;
            txtBoxAforoEsc.Text = string.Empty;
            txtBoxUbicaciónEsc.Text = string.Empty;
            lstBoxEscenarios.ItemsSource = null;
            EscenariosFiltrados.Clear();
        }

        private void btnMyMaps_Click(object sender, RoutedEventArgs e)
        {
            if (FestivalLstB.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un festival primero", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string nombreFestival = FestivalLstB.SelectedItem.ToString();
            Festival fes = festivales.FirstOrDefault(f => f.Nombre.Equals(nombreFestival));
            OpenUrl(fes.mapaLink);
        }
        public bool IsEscrituraPulsado()
        {
            return estado == 1;
        }

        private void btnMapaPlanoPInteres_Click(object sender, RoutedEventArgs e)
        {
            // Verificamos si se ha seleccionado un item en el ListBox
            if (FestivalLstB.SelectedItem != null)
            {
                // Convertimos el elemento seleccionado a string solo si no es null
                string nombreFestival = FestivalLstB.SelectedItem.ToString();

                // Verificamos que el nombre del festival no sea vacío
                if (!string.IsNullOrEmpty(nombreFestival))
                {
                    // Creación y apertura de la ventana con el nombre del festival
                    PlanoFestival ventanaPlanoFestival = new PlanoFestival(nombreFestival);
                    ventanaPlanoFestival.Show();
                    bool isEditMode = IsEscrituraPulsado();
                    ventanaPlanoFestival.ToggleImageStackPanelEnable(isEditMode);
                }
                else
                {
                    MessageBox.Show("El festival seleccionado no tiene un nombre válido.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                // Si no se seleccionó ningún festival, mostramos el mensaje de advertencia
                MessageBox.Show("Selecciona un festival para ver el plano de puntos de interés en su editor gráfico.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }


        private void btnCargarImagenPInteres_Click(object sender, RoutedEventArgs e)
        {
            {
                // Crear el cuadro de diálogo para seleccionar el archivo
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Todos los archivos|*.*"
                };

                // Abrir el cuadro de diálogo y verificar si se seleccionó un archivo
                if (openFileDialog.ShowDialog() == true)
                {
                    try
                    {
                        // Obtener el nombre del archivo seleccionado
                        string fileName = Path.GetFileName(openFileDialog.FileName);

                        // Obtener la ruta base del proyecto
                        string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName; // Obtiene la raíz del proyecto

                        // Construir la ruta hacia la carpeta 'ImagesCarteles' dentro del proyecto
                        string destinationDirectory = Path.Combine(projectDirectory, "EMA\\ImagesPuntosInteres");

                        // Verificar si la carpeta existe, si no, crearla
                        if (!Directory.Exists(destinationDirectory))
                        {
                            Directory.CreateDirectory(destinationDirectory);
                        }

                        // Ruta completa de destino
                        string destinationPath = Path.Combine(destinationDirectory, fileName);

                        // Copiar la imagen seleccionada a la carpeta de destino
                        File.Copy(openFileDialog.FileName, destinationPath, overwrite: true);

                        // Agregar la nueva imagen a la colección del carrusel
                        ImagesEsc.Add(destinationPath);

                        // Asignar imagen a la edición correspondiente

                        var festivalSeleccionado = festivales.FirstOrDefault(f => f.Nombre == FestivalLstB.SelectedItem as string);
                        if (festivalSeleccionado != null)
                        {
                            var listaEdiciones = festivalSeleccionado.Ediciones;
                            var edicionSeleccionada = festivalSeleccionado.Ediciones.FirstOrDefault(ed => ed.Anio == EdicionLstB.SelectedItem as string);

                            if (edicionSeleccionada != null)
                            {
                                edicionSeleccionada.ImgEscP.Add(destinationPath);
                                MessageBox.Show("Imagen añadida correctamente.");
                            }
                            else
                            {
                                MessageBox.Show("No se encontró la edición.");
                            }
                        }
                        else
                        {
                            MessageBox.Show("No se encontró el festival.");
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar la imagen: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void cmBArtistas_SelectionChanged(object sender, SelectionChangedEventArgs e) // Combobox de los componentes(personas) de un grupo
        {
            var edicion = ObtenerEdicionSeleccionada();
            

            if (cmBoxArtistas.SelectedItem != null && lstBoxArtistas.SelectedItem != null)
            {
                string nombreGrupo = lstBoxArtistas.SelectedItem.ToString();
                var nombreArtista = cmBoxArtistas.SelectedItem.ToString();

                if (nombreGrupo != null)
                {
                    var grupoSeleccionado = edicion?.Grupos.FirstOrDefault(g => g.Nombre.Equals(nombreGrupo));
                    var artista = grupoSeleccionado.Artistas.FirstOrDefault(a => a.NombreReal.Equals(nombreArtista));
                    if (artista != null)
                    {
                        txtBoxNombreReal.Text = artista.NombreReal;
                        txtBoxDireccion.Text = artista.Direccion;
                        txtBoxNumeroTelf.Text = artista.NumeroTelf.ToString();
                        txtBoxCorreo.Text = artista.Correo;

                        if (artista.ImagenRuta != null)
                        {
                            btnCargarImagenArtista.Visibility = Visibility.Collapsed;
                            imgArtista.Visibility = Visibility.Visible;
                            BitmapImage bitmap = new BitmapImage(new Uri(artista.ImagenRuta, UriKind.Relative));
                            imgArtista.Source = bitmap;
                        }
                        else
                        {
                            btnCargarImagenArtista.Visibility = Visibility.Visible;
                            imgArtista.Visibility = Visibility.Collapsed;
                        }    
                    }
                }
            }else
            {
                MessageBox.Show("Selecciona un artista para ver sus datos", "Informacion", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnAñadirArtista_Click(object sender, RoutedEventArgs e)
        {
            if (ControlErroresArtista())
            {
                var edicion = ObtenerEdicionSeleccionada();

                if (edicion != null)
                {
                    var grupo = edicion?.Grupos.FirstOrDefault(g => g.Nombre == lstBoxArtistas.SelectedItem.ToString());
                    if (grupo != null)
                    {
                        // Asegurarse de que la colección de artistas esté inicializada
                        if (grupo.Artistas == null)
                        {
                            grupo.Artistas = new List<Artista>();
                        }
                        bool exists = false; 
                        foreach (var item in cmBoxArtistas.Items)
                        {
                            if (item.ToString() == txtBoxNombreReal.Text)
                            {
                                exists = true;
                                break;
                            }
                        }
                        if (!exists)
                        {
                            Artista artista = new Artista();
                            artista.ImagenRuta = null;
                            artista.NombreReal = string.IsNullOrWhiteSpace(txtBoxNombreReal.Text) ? null : txtBoxNombreReal.Text;
                            artista.Direccion = string.IsNullOrWhiteSpace(txtBoxDireccion.Text) ? null : txtBoxDireccion.Text;
                            if (decimal.TryParse(txtBoxNumeroTelf.Text, out decimal numeroTelf))
                            {
                                artista.NumeroTelf = numeroTelf;
                            }
                            artista.Correo = string.IsNullOrWhiteSpace(txtBoxCorreo.Text) ? null : txtBoxCorreo.Text;

                            grupo.Artistas.Add(artista);
                            cmBoxArtistas.ItemsSource = grupo.Artistas.Select(a => a.NombreReal).ToList();
                            cmBoxArtistas.SelectedItem = artista.NombreReal;
                            MessageBox.Show($"Artista añadido correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                            cmBoxArtistas.ItemsSource = (grupo.Artistas.Select(a => a.NombreReal).ToList()) ?? new List<string>();
                        }
                        else
                        {
                            MessageBox.Show($"El artista ya existe", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }


                    }
                    else
                    {
                        MessageBox.Show($"Selecciona un grupo", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show($"Selecciona un festival y una edición", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            
        }

        private void btnEliminarArtista_Click(object sender, RoutedEventArgs e)
        {
            var edicion = ObtenerEdicionSeleccionada();

            if (edicion != null)
            {
                var grupo = edicion?.Grupos.FirstOrDefault(g => g.Nombre == lstBoxArtistas.SelectedItem.ToString());
                if (grupo != null)
                {
                    try
                    {
                        var removingElement = grupo.Artistas.FirstOrDefault(g => g.NombreReal == cmBoxArtistas.SelectedItem.ToString());
                        grupo.Artistas.Remove(removingElement);
                        cmBoxArtistas.ItemsSource = grupo.Artistas.Select(a => a.NombreReal).ToList();
                        cmBoxArtistas.SelectedItem = null;
                        imgArtista.Source = null;
                        txtBoxNombreReal.Text = string.Empty;
                        txtBoxDireccion.Text = string.Empty;
                        txtBoxNumeroTelf.Text = string.Empty;
                        txtBoxCorreo.Clear();
                        MessageBox.Show($"Artista eliminado correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Selecciona un artista para eliminarlo: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                }
                else
                {
                    MessageBox.Show($"Selecciona un grupo", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show($"Selecciona un festival y una edición", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedCurrency = (sender as ComboBox)?.SelectedItem as string;
            switch (selectedCurrency)
            {
                case "€":
                    btnEur_Click(sender, e);
                    break;
                case "$":
                    btnDolar_Click(sender, e);
                    break;
                case "£":
                    btnLibra_Click(sender, e);
                    break;
            }
        }

        private void ComboBoxC_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedCurrency = (sender as ComboBox)?.SelectedItem as string;
            switch (selectedCurrency)
            {
                case "€":
                    btnEurC_Click(sender, e);
                    break;
                case "$":
                    btnDolarC_Click(sender, e);
                    break;
                case "£":
                    btnLibraC_Click(sender, e);
                    break;
            }
        }
        private void btnEurC_Click(object sender, RoutedEventArgs e)
        {
            if (edicionSeleccionada != null)
            {
                tasaConversionC = 1.0m; // Los precios están ya en euros.
                simboloMonedaC = "€";
                ActualizarCache();
            }
            else
            {
                MessageBox.Show("No se ha seleccionado ninguna edición.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnDolarC_Click(object sender, RoutedEventArgs e)
        {
            if (edicionSeleccionada != null)
            {
                tasaConversionC = 1.04m; // (ajusta según el tipo real).
                simboloMonedaC = "$";
                ActualizarCache();
            }
            else
            {
                MessageBox.Show("No se ha seleccionado ninguna edición.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnLibraC_Click(object sender, RoutedEventArgs e)
        {
            if (edicionSeleccionada != null)
            {
                tasaConversionC = 0.83m; // (ajusta según el tipo real).
                simboloMonedaC = "£";
                ActualizarCache();
            }
            else
            {
                MessageBox.Show("No se ha seleccionado ninguna edición.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnEur_Click(object sender, RoutedEventArgs e)
        {
            if (edicionSeleccionada != null)
            {
                tasaConversion = 1.0m; // Los precios están ya en euros.
                simboloMoneda = "€";
                ActualizarPrecioEntrada(edicionSeleccionada);
                ActualizarCache();
            }
            else
            {
                MessageBox.Show("No se ha seleccionado ninguna edición.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnDolar_Click(object sender, RoutedEventArgs e)
        {
            if (edicionSeleccionada != null)
            {
                tasaConversion = 1.04m; // (ajusta según el tipo real).
                simboloMoneda = "$";
                ActualizarPrecioEntrada(edicionSeleccionada);
                ActualizarCache();
            }
            else
            {
                MessageBox.Show("No se ha seleccionado ninguna edición.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnLibra_Click(object sender, RoutedEventArgs e)
        {
            if (edicionSeleccionada != null)
            {
                tasaConversion = 0.83m; // (ajusta según el tipo real).
                simboloMoneda = "£";
                ActualizarPrecioEntrada(edicionSeleccionada);
                ActualizarCache();
            }
            else
            {
                MessageBox.Show("No se ha seleccionado ninguna edición.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnAboutUs_Click(object sender, RoutedEventArgs e)
        {
            About ventanaAbout = new About();
            ventanaAbout.Show();
        }

        private void LimpiarFestival()
        {
            txtNombre.Text = string.Empty;
            dpFechaInicio.Text = string.Empty;
            dpFechaFin.Text = string.Empty;
            txtUbicacion.Text = string.Empty;
            rbPlaneado.IsChecked = false;
            rbNormal.IsChecked = false;
            rbPasado.IsChecked = false;
            rbAtrasado.IsChecked = false;
            rbCancelado.IsChecked = false;
            rbVIP.IsChecked = false;
            txtPrecioEntradaNormal.Text = string.Empty;
            txtPrecioEntradaVIP.Text = string.Empty;
        }

        private void LimpiarTodosLosCampos()
        {
            txtBoxNombre.Clear();
            txtBoxGenero.Clear();
            txtBoxBiografia.Clear();
            txtBoxContacto.Clear();
            txtBoxCache.Clear();
            cmBoxEscenario.SelectedItem = null;
            dpDia.Text = string.Empty;
            txtBoxHora.Clear();
            rbConfirmado.IsChecked = false;
            rbCanceladoArtis.IsChecked = false;
            txtBoxAlojamiento.Clear();
            txtBoxPeticiones.Clear();
            cmBoxArtistas.ItemsSource = null;
            imgArtista.Source = null;
            txtBoxNombreReal.Clear();
            EscenariosFiltrados.Clear(); // Limpiar el DataGrid si no hay escenario seleccionado
            txtBoxNombreEsc.Clear();
            txtBoxAforoEsc.Clear();
            txtBoxUbicaciónEsc.Clear();
        }

        private void btnModificarArtista_Click(object sender, RoutedEventArgs e)
        {
            if (ControlErroresArtista())
            {
                var edicion = ObtenerEdicionSeleccionada();

                if (edicion != null)
                {
                    var grupo = edicion?.Grupos.FirstOrDefault(g => g.Nombre == lstBoxArtistas.SelectedItem.ToString());
                    if (grupo != null)
                    {
                        // Asegurarse de que la colección de artistas esté inicializada
                        if (grupo.Artistas == null)
                        {
                            grupo.Artistas = new List<Artista>();
                        }

                        Artista artista = grupo.Artistas.FirstOrDefault(a => a.NombreReal.Equals(cmBoxArtistas.SelectedItem.ToString()));
                        artista.ImagenRuta = null;
                        artista.NombreReal = string.IsNullOrWhiteSpace(txtBoxNombreReal.Text) ? null : txtBoxNombreReal.Text;
                        artista.Direccion = string.IsNullOrWhiteSpace(txtBoxDireccion.Text) ? null : txtBoxDireccion.Text;
                        if (decimal.TryParse(txtBoxNumeroTelf.Text, out decimal numeroTelf))
                        {
                            artista.NumeroTelf = numeroTelf;
                        }
                        artista.Correo = string.IsNullOrWhiteSpace(txtBoxCorreo.Text) ? null : txtBoxCorreo.Text;

                        cmBoxArtistas.ItemsSource = grupo.Artistas.Select(a => a.NombreReal).ToList();
                        cmBoxArtistas.SelectedItem = artista.NombreReal;
                        MessageBox.Show($"Artista modificado correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                        cmBoxArtistas.ItemsSource = (grupo.Artistas.Select(a => a.NombreReal).ToList()) ?? new List<string>();
                    }
                    else
                    {
                        MessageBox.Show($"Selecciona un grupo", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show($"Selecciona un festival y una edición", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnModMapa_Click(object sender, RoutedEventArgs e)
        {
            if (edicionSeleccionada != null && lstBoxEscenarios.SelectedItem != null)
            {
                mapa = txtBoxModMapa.Text;
                mapaChanged = true;
                txtBoxModMapa.Text = "Correcto! Pulsa modificar para guardar los cambios";
            }
            else
            {
                MessageBox.Show("Selecciona un festival, una edición y un escenario", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Evento KeyDown para capturar atajos
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.M && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                ModificarBtn_Click(null, null);
            }
            else if (e.Key == Key.I && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                InsertarBtn_Click(null, null); // Simula clic en el botón 2
            }
            else if (e.Key == Key.E && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                EliminarBtn_Click(null, null); // Simula clic en el botón 2
            }
        }
    }

}

