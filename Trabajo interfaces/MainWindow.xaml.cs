using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.IO;
using Newtonsoft.Json;
using Microsoft.Win32;

namespace Trabajo_interfaces
{
    public partial class MainWindow : Window
    {
        private Window1 ventanaSecundariaDetalles;
        public ObservableCollection<Mesa> ListaMesa { get; set; }
        public List<Plato> MenuPlatos { get; set; }
        private Mesa mesaActualSeleccionada = null;

        public MainWindow()
        {
            InitializeComponent();
            CargarDatosIniciales();
            DibujarMesasEnCanvas();
        }
        private void CargarDatosIniciales()
        {
            MenuPlatos = new List<Plato>
            {
            // Primeros
            new Plato { Nombre = "Ensalada César", Categoria = Categoria.Primero, Precio = 8.50m },
            new Plato { Nombre = "Sopa de Pescado", Categoria = Categoria.Primero, Precio = 7.00m },
            new Plato { Nombre = "Croquetas de Jamón", Categoria = Categoria.Primero, Precio = 9.00m },
            // Segundos
            new Plato { Nombre = "Entrecot a la Pimienta", Categoria = Categoria.Segundo, Precio = 18.50m },
            new Plato { Nombre = "Salmón a la Naranja", Categoria = Categoria.Segundo, Precio = 16.00m },
            new Plato { Nombre = "Paella Valenciana", Categoria = Categoria.Segundo, Precio = 12.50m },
            // Postres
            new Plato { Nombre = "Tarta de Queso", Categoria = Categoria.Postre, Precio = 5.50m },
            new Plato { Nombre = "Fruta de Temporada", Categoria = Categoria.Postre, Precio = 4.00m },
            new Plato { Nombre = "Brownie con Helado", Categoria = Categoria.Postre, Precio = 6.00m }
            };
            ListaMesa = new ObservableCollection<Mesa>();

            // Mesa 1: Libre
            ListaMesa.Add(new Mesa { Id = 1, MaxComensales = 4, Estado = EstadoMesa.Libre });

            // Mesa 2: Ocupada (Con Comanda)
            var mesa2 = new Mesa { Id = 2, MaxComensales = 2, ComensalesActuales = 2, Estado = EstadoMesa.OcupadaConComanda };
            var comanda2 = new Comanda();
            comanda2.ListaPlatos.Add(new PlatoCantidad { Plato = ObtenerPlato("Ensalada César"), Cantidad = 1 });
            comanda2.ListaPlatos.Add(new PlatoCantidad { Plato = ObtenerPlato("Entrecot a la Pimienta"), Cantidad = 2 });
            comanda2.ListaPlatos.Add(new PlatoCantidad { Plato = ObtenerPlato("Tarta de Queso"), Cantidad = 2 });
            mesa2.HistorialComandas.Add(comanda2);
            ListaMesa.Add(mesa2);
            // Mesa 3: Ocupada (Con Comanda)
            var mesa3 = new Mesa { Id = 3, MaxComensales = 4, ComensalesActuales = 4, Estado = EstadoMesa.OcupadaConComanda };
            var comanda3 = new Comanda();
            comanda3.ListaPlatos.Add(new PlatoCantidad { Plato = ObtenerPlato("Sopa de Pescado"), Cantidad = 2 });
            comanda3.ListaPlatos.Add(new PlatoCantidad { Plato = ObtenerPlato("Paella Valenciana"), Cantidad = 2 });
            comanda3.ListaPlatos.Add(new PlatoCantidad { Plato = ObtenerPlato("Fruta de Temporada"), Cantidad = 3 });
            mesa3.HistorialComandas.Add(comanda3);
            ListaMesa.Add(mesa3);
            // Mesa 4: Ocupada (Con Comanda) - CON DOS GRUPOS CONSECUTIVOS
            var mesa4 = new Mesa { Id = 4, MaxComensales = 6, ComensalesActuales = 6, Estado = EstadoMesa.OcupadaConComanda };

            // Comanda anterior (Grupo previo)
            var comanda4Anterior = new Comanda();
            comanda4Anterior.ListaPlatos.Add(new PlatoCantidad { Plato = ObtenerPlato("Croquetas de Jamón"), Cantidad = 2 });
            comanda4Anterior.ListaPlatos.Add(new PlatoCantidad { Plato = ObtenerPlato("Entrecot a la Pimienta"), Cantidad = 2 });
            mesa4.HistorialComandas.Add(comanda4Anterior);
            // Comanda actual
            var comanda4 = new Comanda();
            comanda4.ListaPlatos.Add(new PlatoCantidad { Plato = ObtenerPlato("Salmón a la Naranja"), Cantidad = 3 });
            comanda4.ListaPlatos.Add(new PlatoCantidad { Plato = ObtenerPlato("Tarta de Queso"), Cantidad = 2 });
            mesa4.HistorialComandas.Add(comanda4);
            ListaMesa.Add(mesa4);
            // Mesa 5: Reservada
            ListaMesa.Add(new Mesa { Id = 5, MaxComensales = 8, Estado = EstadoMesa.Reservada });

            SuscribirseAEventosDeMesas();
        }
        // Método auxiliar para evitar expresiones lambda en CargarDatosIniciales
        private Plato ObtenerPlato(string nombre)
        {
            foreach (var plato in MenuPlatos)
            {
                if (plato.Nombre == nombre)
                    return plato;
            }
            return null;
        }
        private void DibujarMesasEnCanvas()
        {
            SalaCanvas.Children.Clear();
            Point[] posiciones = new Point[]
            {
            new Point(50, 50),   // Mesa 1
            new Point(200, 50),  // Mesa 2
            new Point(350, 50),  // Mesa 3
            new Point(50, 250),  // Mesa 4
            new Point(200, 250)  // Mesa 5
            };
            for (int i = 0; i < ListaMesa.Count; i++)
            {
                Mesa mesa = ListaMesa[i];
                // 1. Rectángulo
                Rectangle rectMesa = new Rectangle
                {
                    Width = 100,
                    Height = 100,
                    Stroke = Brushes.Black,
                    StrokeThickness = 2,
                    RadiusX = 10,
                    RadiusY = 10,
                    Cursor = Cursors.Hand
                };
                // 2. Color según estado
                switch (mesa.Estado)
                {
                    case EstadoMesa.Libre:
                        rectMesa.Fill = Brushes.Gray;
                        break;
                    case EstadoMesa.Reservada:
                        rectMesa.Fill = Brushes.Yellow;
                        break;
                    case EstadoMesa.OcupadaSinComanda:
                        rectMesa.Fill = Brushes.Cyan;
                        break;
                    case EstadoMesa.OcupadaConComanda:
                        rectMesa.Fill = Brushes.DarkGreen;
                        break;
                }
                TextBlock txtId = new TextBlock
                {
                    Text = $"Mesa {mesa.Id}{Environment.NewLine}({mesa.ComensalesActuales}/{mesa.MaxComensales})",
                    FontSize = 14,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.Black,
                    TextAlignment = TextAlignment.Center,
                    IsHitTestVisible = false
                };
                // 4. Conexión de datos (Tag)
                rectMesa.Tag = mesa;
                rectMesa.MouseLeftButtonDown += Mesa_Click;
                // 5. Posicionamiento
                Canvas.SetLeft(rectMesa, posiciones[i].X);
                Canvas.SetTop(rectMesa, posiciones[i].Y);
                Canvas.SetLeft(txtId, posiciones[i].X + 20);
                Canvas.SetTop(txtId, posiciones[i].Y + 30);
                // Añadir tooltip con notas
                string tooltipText = $"Mesa {mesa.Id}";
                if (mesa.NotasMesa != null && mesa.NotasMesa.Count > 0)
                {
                    tooltipText += "\n";
                    foreach (var nota in mesa.NotasMesa)
                    {
                        tooltipText += $"\n• {nota}";
                    }
                }
                rectMesa.ToolTip = tooltipText;
                SalaCanvas.Children.Add(rectMesa);
                SalaCanvas.Children.Add(txtId);
            }
        }
        private void SuscribirseAEventosDeMesas()
        {
            ListaMesa.CollectionChanged += ListaMesa_CollectionChanged;
            foreach (var mesa in ListaMesa)
            {
                SuscribirseAEventosDeMesa(mesa);
            }
        }
        private void SuscribirseAEventosDeMesa(Mesa mesa)
        {
            mesa.PropertyChanged += Mesa_PropertyChanged;
            mesa.HistorialComandas.CollectionChanged += HistorialComandas_CollectionChanged;
            foreach (var comanda in mesa.HistorialComandas)
            {
                SuscribirseAEventosDeComanda(comanda);
            }
        }
        private void SuscribirseAEventosDeComanda(Comanda comanda)
        {
            comanda.PropertyChanged += Comanda_PropertyChanged;
            comanda.ListaPlatos.CollectionChanged += ListaPlatos_CollectionChanged;
            foreach (var platoCant in comanda.ListaPlatos)
            {
                platoCant.PropertyChanged += PlatoCantidad_PropertyChanged;
            }
        }
        private void ListaMesa_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (Mesa mesa in e.NewItems)
                {
                    SuscribirseAEventosDeMesa(mesa);
                }
            }
            ActualizarUI();
        }
        private void Mesa_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            ActualizarUI();
        }
        private void HistorialComandas_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (Comanda comanda in e.NewItems)
                {
                    SuscribirseAEventosDeComanda(comanda);
                }
            }
            ActualizarUI();
        }
        private void Comanda_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            ActualizarUI();
        }
        private void ListaPlatos_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (PlatoCantidad pc in e.NewItems)
                {
                    pc.PropertyChanged += PlatoCantidad_PropertyChanged;
                }
            }
            ActualizarUI();
        }
        private void PlatoCantidad_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            ActualizarUI();
        }
        private void ActualizarUI()
        {
            DibujarMesasEnCanvas();
            SeleccionarMesa(mesaActualSeleccionada);
            ventanaSecundariaDetalles?.ActualizarListaMesas();
            // Actualizar gráficos si están visibles
            if (MainTabControl.SelectedItem is TabItem tab)
            {
                if (tab.Header.ToString() == "Estadística Global")
                {
                    GenerarGraficoGlobal();
                }
                else if (tab.Header.ToString() == "Estadística Mesa" && mesaActualSeleccionada != null)
                {
                    GenerarGraficoMesa(mesaActualSeleccionada);
                }
            }
        }
        private void Mesa_Click(object sender, MouseButtonEventArgs e)
        {
            Rectangle rectSeleccionado = (Rectangle)sender;
            Mesa mesaSeleccionada = (Mesa)rectSeleccionado.Tag;
            // 1. Actualizamos localmente (el método SeleccionarMesa ya se encarga de avisar a Window1)
            SeleccionarMesa(mesaSeleccionada);
        }
        private void SeleccionarMesa(Mesa mesa)
        {
            mesaActualSeleccionada = mesa;
            // Actualizar visualmente la selección en el Canvas
            foreach (var child in SalaCanvas.Children)
            {
                if (child is Rectangle rect && rect.Tag is Mesa m)
                {
                    if (mesa != null && m.Id == mesa.Id)
                    {
                        rect.Stroke = Brushes.Red;
                        rect.StrokeThickness = 4;
                    }
                    else
                    {
                        rect.Stroke = Brushes.Black;
                        rect.StrokeThickness = 2;
                    }
                }
            }
            if (mesaActualSeleccionada == null)
            {
                TabEstadisticaGlobal.IsEnabled = true;
                TabEstadisticaMesa.IsEnabled = false;
            }
            if (mesaActualSeleccionada != null)
            {
                TabEstadisticaGlobal.IsEnabled = false;
                TabEstadisticaMesa.IsEnabled = true;
            }
            // 1. Sincronización CRÍTICA: Avisar a Window1 (si existe)
            if (ventanaSecundariaDetalles != null)
            {
                ventanaSecundariaDetalles.SeleccionarMesaDesdeFuera(mesa);
            }
            // 2. Actualizar botones locales
            ActualizarBotonesDeEstado(mesa);
            // 3. Actualizar textos locales
            if (mesa == null)
            {
                // Si es null, limpiamos los textos del panel lateral
                InfoId.Text = "-";
                InfoEstado.Text = "-";
                InfoMaxComensales.Text = "-";
                InfoComensalesActuales.Text = "-";
                InfoNumPlatos.Text = "-";
                InfoPrecioTotal.Text = "-";
                return;
            }
            // Si hay mesa, mostramos sus datos
            InfoId.Text = mesa.Id.ToString();
            InfoEstado.Text = mesa.Estado.ToString();
            InfoMaxComensales.Text = mesa.MaxComensales.ToString();
            InfoComensalesActuales.Text = mesa.ComensalesActuales.ToString();
            if (mesa.Estado == EstadoMesa.OcupadaConComanda && mesa.ComandaActual != null)
            {
                int totalPlatos = 0;
                foreach (var pc in mesa.ComandaActual.ListaPlatos)
                {
                    totalPlatos += pc.Cantidad;
                }
                InfoNumPlatos.Text = totalPlatos.ToString();
                InfoPrecioTotal.Text = $"{mesa.ComandaActual.Total:F2} €";
            }
            else
            {
                InfoNumPlatos.Text = "-";
                InfoPrecioTotal.Text = "-";
            }
            // Actualizar notas de mesa
            if (mesa != null)
            {
                LstNotasMesa.ItemsSource = null;
                LstNotasMesa.ItemsSource = mesa.NotasMesa;
                TxtNuevaNota.IsEnabled = true;
                BtnAnadirNota.IsEnabled = true;
            }
            else
            {
                LstNotasMesa.ItemsSource = null;
                TxtNuevaNota.Text = "";
                TxtNuevaNota.IsEnabled = false;
                BtnAnadirNota.IsEnabled = false;
                BtnEliminarNota.IsEnabled = false;
            }
        }
        // Evento que viene de la Ventana Secundaria (Secondary -> Main)
        private void OnMesaSeleccionadaEnSecundaria(object sender, MesaSelectionChangedEventArgs e)
        {
            // Cuando seleccionan en la lista de Window1, nos avisan y actualizamos aquí.
            // Al llamar a SeleccionarMesa, se intentará llamar de vuelta a Window1,
            // pero Window1 tiene una protección (if selected == mesa return) así que es seguro.
            SeleccionarMesa(e.MesaSeleccionada);
        }
        private void VerDetallesMesas_Click(object sender, RoutedEventArgs e)
        {
            if (ventanaSecundariaDetalles == null || !ventanaSecundariaDetalles.IsLoaded)
            {
                ventanaSecundariaDetalles = new Window1();
                ventanaSecundariaDetalles.SetDataSource(ListaMesa);
                ventanaSecundariaDetalles.MesaSeleccionadaCambio += OnMesaSeleccionadaEnSecundaria;
                ventanaSecundariaDetalles.Closed += VentanaSecundaria_Closed;
            }
            ventanaSecundariaDetalles.Show();
            ventanaSecundariaDetalles.Activate();
            // Si ya teníamos una mesa seleccionada al abrir, la marcamos en la nueva ventana
            if (mesaActualSeleccionada != null)
            {
                ventanaSecundariaDetalles.SeleccionarMesaDesdeFuera(mesaActualSeleccionada);
            }
        }
        private void VentanaSecundaria_Closed(object sender, EventArgs e)
        {
            ventanaSecundariaDetalles = null;
        }
        private void ActualizarBotonesDeEstado(Mesa mesa)
        {
            if (mesa == null)
            {
                BtnReservar.IsEnabled = false;
                BtnOcupar.IsEnabled = false;
                BtnLiberar.IsEnabled = false;
                BtnGestionarComanda.IsEnabled = false;
                BtnGestionarComanda.Content = "Crear Comanda";
                return;
            }
            // REGLA 1: Solo se puede RESERVAR si la mesa está LIBRE.
            BtnReservar.IsEnabled = (mesa.Estado == EstadoMesa.Libre);
            // REGLA 2: Se puede OCUPAR si está LIBRE o si ya estaba RESERVADA.
            BtnOcupar.IsEnabled = (mesa.Estado == EstadoMesa.Libre || mesa.Estado == EstadoMesa.Reservada);
            // REGLA 4: Gestionar Comanda
            if (mesa.Estado == EstadoMesa.OcupadaSinComanda)
            {
                BtnGestionarComanda.IsEnabled = true;
                BtnGestionarComanda.Content = "Crear Comanda";
            }
            else if (mesa.Estado == EstadoMesa.OcupadaConComanda)
            {
                BtnGestionarComanda.IsEnabled = true;
                BtnGestionarComanda.Content = "Editar Comanda";
            }
            else
            {
                BtnGestionarComanda.IsEnabled = false;
                BtnGestionarComanda.Content = "Crear Comanda";
            }
            // REGLA 3: Solo se puede LIBERAR si la mesa está OCUPADA.
            BtnLiberar.IsEnabled = (mesa.Estado == EstadoMesa.OcupadaConComanda || mesa.Estado == EstadoMesa.OcupadaSinComanda || mesa.Estado == EstadoMesa.Reservada);
        }
        private void BtnGestionarComanda_Click(object sender, RoutedEventArgs e)
        {
            if (mesaActualSeleccionada == null) return;
            if (mesaActualSeleccionada.ComandaActual == null)
            {
                mesaActualSeleccionada.HistorialComandas.Add(new Comanda());
            }
            Comanda comandaActiva = mesaActualSeleccionada.ComandaActual;
            VentanaComanda ventana = new VentanaComanda(mesaActualSeleccionada.Id, MenuPlatos, comandaActiva.ListaPlatos);
            ventana.Owner = this;
            bool? resultado = ventana.ShowDialog();
            if (resultado == true)
            {
                comandaActiva.ListaPlatos = ventana.ComandaTemporal;
                if (comandaActiva.ListaPlatos.Count > 0)
                {
                    mesaActualSeleccionada.Estado = EstadoMesa.OcupadaConComanda;
                }
                else
                {
                    mesaActualSeleccionada.Estado = EstadoMesa.OcupadaSinComanda;
                }
            }
        }
        private void BtnIniciarJornada_Click(object sender, RoutedEventArgs e)
        {
            foreach (var mesa in ListaMesa)
            {
                mesa.Estado = EstadoMesa.Libre;
                mesa.ComensalesActuales = 0;
                mesa.HistorialComandas.Clear();
            }
            // Reset tabs
            SeleccionarMesa(null);
        }

        private void CambiarEstado_Click(object sender, RoutedEventArgs e)
        {
            if (mesaActualSeleccionada == null) return;
            Button btn = (Button)sender;
            if (btn.Name == "BtnReservar")
            {
                mesaActualSeleccionada.Estado = EstadoMesa.Reservada;
                mesaActualSeleccionada.ComensalesActuales = 0;
            }
            else if (btn.Name == "BtnOcupar")
            {
                string input = PedirInput(
                    $"Introduce número de comensales (Max {mesaActualSeleccionada.MaxComensales}):",
                    "Ocupar Mesa", "2");
                if (int.TryParse(input, out int num) && num > 0 && num <= mesaActualSeleccionada.MaxComensales)
                {
                    mesaActualSeleccionada.Estado = EstadoMesa.OcupadaSinComanda;
                    mesaActualSeleccionada.ComensalesActuales = num;
                    mesaActualSeleccionada.HistorialComandas.Add(new Comanda());
                }
                else
                {
                    if (input != null) MessageBox.Show("Número de comensales no válido.");
                    return;
                }
            }
            else if (btn.Name == "BtnLiberar")
            {
                if (MessageBox.Show("¿Desea liberar la mesa? Se cerrará la cuenta actual.", "Liberar Mesa", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    mesaActualSeleccionada.Estado = EstadoMesa.Libre;
                    mesaActualSeleccionada.ComensalesActuales = 0;
                }
                else return;
            }
        }
        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(e.Source is TabControl) || MainTabControl.SelectedItem == null) return;
            TabItem tab = (TabItem)MainTabControl.SelectedItem;
            string header = tab.Header.ToString();
            if (header == "Estadística Global")
            {
                GenerarGraficoGlobal();
            }
            else if (header == "Estadística Mesa")
            {
                if (mesaActualSeleccionada != null)
                {
                    TituloEstadisticaMesa.Text = $"Estadísticas de la Mesa {mesaActualSeleccionada.Id}";
                    GenerarGraficoMesa(mesaActualSeleccionada);
                }
                else
                {
                    TituloEstadisticaMesa.Text = "No hay ninguna mesa seleccionada.";
                    CanvasMesa.Children.Clear();
                }
            }
        }
        private void SalaCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Comprobamos si el clic fue en el propio Canvas (el fondo) y NO en un rectángulo
            if (e.OriginalSource == SalaCanvas)
            {
                // Limpiamos selección local. 
                // Al pasar null, SeleccionarMesa llamará a Window1.SeleccionarMesaDesdeFuera(null),
                // lo cual limpiará la selección en la otra ventana también.
                SeleccionarMesa(null);
            }
        }

        // --- MÉTODOS GRÁFICOS ---
        private void GenerarGraficoGlobal()
        {
            Dictionary<string, int> platosPorMesa = new Dictionary<string, int>();
            foreach (var mesa in ListaMesa)
            {
                int totalPlatos = 0;
                foreach (var comanda in mesa.HistorialComandas)
                {
                    foreach (var platoCant in comanda.ListaPlatos)
                    {
                        totalPlatos += platoCant.Cantidad;
                    }
                }
                platosPorMesa.Add($"Mesa {mesa.Id}", totalPlatos);
            }
            DibujarGraficaBarras(CanvasGlobal, platosPorMesa);
        }
        private void DibujarGraficaBarras(Canvas canvas, Dictionary<string, int> datos)
        {
            canvas.Children.Clear();
            if (datos.Count == 0) return;
            double x = 10;
            double canvasHeight = canvas.ActualHeight > 0 ? canvas.ActualHeight : 300;

            // Cálculo manual del máximo para evitar LINQ Max()
            double maxVal = 1;
            if (datos.Values.Count > 0)
            {
                double currentMax = 0;
                foreach (var val in datos.Values)
                {
                    if (val > currentMax) currentMax = val;
                }
                maxVal = currentMax;
            }
            if (maxVal == 0) maxVal = 1;
            double escala = (canvasHeight - 60) / maxVal;
            foreach (var item in datos)
            {
                double alturaBarra = item.Value * escala;
                if (alturaBarra < 5) alturaBarra = 5;
                Rectangle barra = new Rectangle
                {
                    Width = 40,
                    Height = alturaBarra,
                    Fill = Brushes.CornflowerBlue,
                    Stroke = Brushes.Navy
                };
                Canvas.SetLeft(barra, x);
                Canvas.SetTop(barra, canvasHeight - alturaBarra - 30);
                TextBlock txtCant = new TextBlock { Text = item.Value.ToString(), FontWeight = FontWeights.Bold };
                Canvas.SetLeft(txtCant, x + 15);
                Canvas.SetTop(txtCant, canvasHeight - alturaBarra - 50);
                TextBlock txtNombre = new TextBlock
                {
                    Text = item.Key.Length > 8 ? item.Key.Substring(0, 8) + "." : item.Key,
                    FontSize = 10,
                    ToolTip = item.Key
                };
                Canvas.SetLeft(txtNombre, x);
                Canvas.SetTop(txtNombre, canvasHeight - 25);
                canvas.Children.Add(barra);
                canvas.Children.Add(txtCant);
                canvas.Children.Add(txtNombre);
                x += 60;
            }
        }
        private void GenerarGraficoMesa(Mesa mesa)
        {
            var datos = new Dictionary<Categoria, Dictionary<string, int>>
        {
            { Categoria.Primero, new Dictionary<string, int>() },
            { Categoria.Segundo, new Dictionary<string, int>() },
            { Categoria.Postre, new Dictionary<string, int>() }
        };
            foreach (var comanda in mesa.HistorialComandas)
            {
                foreach (var pc in comanda.ListaPlatos)
                {
                    if (datos.ContainsKey(pc.Plato.Categoria))
                    {
                        if (datos[pc.Plato.Categoria].ContainsKey(pc.Plato.Nombre))
                            datos[pc.Plato.Categoria][pc.Plato.Nombre] += pc.Cantidad;
                        else
                            datos[pc.Plato.Categoria][pc.Plato.Nombre] = pc.Cantidad;
                    }
                }
            }
            DibujarGraficaApilada(CanvasMesa, datos);
        }
        private void DibujarGraficaApilada(Canvas canvas, Dictionary<Categoria, Dictionary<string, int>> datos)
        {
            canvas.Children.Clear();
            // Cálculo manual del total máximo para evitar LINQ Sum()
            int maxTotal = 0;
            foreach (var cat in datos.Values)
            {
                int sum = 0;
                foreach (var val in cat.Values)
                {
                    sum += val;
                }

                if (sum > maxTotal) maxTotal = sum;
            }
            if (maxTotal == 0) return;
            double canvasHeight = canvas.ActualHeight > 0 ? canvas.ActualHeight : 300;
            double canvasWidth = canvas.ActualWidth > 0 ? canvas.ActualWidth : 400;
            double margin = 40;
            double availableHeight = canvasHeight - margin * 2;
            double scale = availableHeight / maxTotal;
            double barWidth = 60;
            double spacing = (canvasWidth - (barWidth * 3)) / 4;
            var categories = new[] { Categoria.Primero, Categoria.Segundo, Categoria.Postre };
            var colors = new Brush[] { Brushes.LightBlue, Brushes.LightGreen, Brushes.LightCoral, Brushes.Orange, Brushes.Purple, Brushes.Teal };
            int colorIndex = 0;
            for (int i = 0; i < categories.Length; i++)
            {
                var cat = categories[i];
                var platos = datos[cat];
                double x = spacing + (barWidth + spacing) * i;
                double currentY = canvasHeight - margin;
                // Label
                TextBlock lbl = new TextBlock { Text = cat.ToString(), FontWeight = FontWeights.Bold };
                Canvas.SetLeft(lbl, x + 5);
                Canvas.SetTop(lbl, currentY + 5);
                canvas.Children.Add(lbl);
                foreach (var plato in platos)
                {
                    double h = plato.Value * scale;
                    if (h < 1) h = 1;
                    Rectangle rect = new Rectangle
                    {
                        Width = barWidth,
                        Height = h,
                        Fill = colors[colorIndex % colors.Length],
                        Stroke = Brushes.Gray,
                        StrokeThickness = 1,
                        ToolTip = $"{plato.Key} {plato.Value}"
                    };
                    Canvas.SetLeft(rect, x);
                    Canvas.SetTop(rect, currentY - h);
                    canvas.Children.Add(rect);
                    currentY -= h;
                    colorIndex++;
                }
            }
        }
        // --- INPUT BOX ---
        private string PedirInput(string texto, string titulo, string valorDefecto = "")
        {
            Window window = new Window()
            {
                Width = 300,
                Height = 150,
                Title = titulo,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                WindowStyle = WindowStyle.ToolWindow
            };
            StackPanel stack = new StackPanel() { Margin = new Thickness(10) };
            TextBlock lbl = new TextBlock() { Text = texto, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10) };
            TextBox txt = new TextBox() { Text = valorDefecto };
            txt.SelectAll();
            StackPanel botones = new StackPanel() { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 10, 0, 0) };
            Button btnOk = new Button() { Content = "Aceptar", Width = 70, IsDefault = true, Margin = new Thickness(0, 0, 10, 0) };
            Button btnCancel = new Button() { Content = "Cancelar", Width = 70, IsCancel = true };
            btnOk.Click += BtnAceptarInput_Click;
            botones.Children.Add(btnOk); botones.Children.Add(btnCancel);
            stack.Children.Add(lbl); stack.Children.Add(txt); stack.Children.Add(botones);
            window.Content = stack;
            window.Loaded += InputWindow_Loaded;
            if (window.ShowDialog() == true)
            {
                return txt.Text;
            }
            return null;
        }
        private void BtnAceptarInput_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                Window w = Window.GetWindow(btn);
                if (w != null)
                {
                    w.DialogResult = true;
                    w.Close();
                }
            }
        }
        private void InputWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Window w = sender as Window;
            if (w != null)
            {
                StackPanel sp = w.Content as StackPanel;
                if (sp != null)
                {
                    foreach (var child in sp.Children)
                    {
                        TextBox t = child as TextBox;
                        if (t != null)
                        {
                            t.Focus();
                            break;
                        }
                    }
                }
            }
        }
        // --- GESTIÓN DE NOTAS DE MESA ---
        private void LstNotasMesa_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            BtnEliminarNota.IsEnabled = (LstNotasMesa.SelectedItem != null);
        }
        private void BtnAnadirNota_Click(object sender, RoutedEventArgs e)
        {
            if (mesaActualSeleccionada == null) return;
    
            string nota = TxtNuevaNota.Text.Trim();
            if (string.IsNullOrEmpty(nota))
            {
                MessageBox.Show("Escribe una nota antes de añadir.", "Aviso", 
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
    
            mesaActualSeleccionada.NotasMesa.Add(nota);
            TxtNuevaNota.Text = "";
    
            // Refrescar lista
            LstNotasMesa.ItemsSource = null;
            LstNotasMesa.ItemsSource = mesaActualSeleccionada.NotasMesa;
    
            // Actualizar tooltip
            ActualizarTooltipMesa(mesaActualSeleccionada);
        }
        private void BtnEliminarNota_Click(object sender, RoutedEventArgs e)
        {
            if (mesaActualSeleccionada == null || LstNotasMesa.SelectedItem == null) return;
    
            string notaSeleccionada = LstNotasMesa.SelectedItem.ToString();
            mesaActualSeleccionada.NotasMesa.Remove(notaSeleccionada);
    
            // Refrescar lista
            LstNotasMesa.ItemsSource = null;
            LstNotasMesa.ItemsSource = mesaActualSeleccionada.NotasMesa;
    
            BtnEliminarNota.IsEnabled = false;
    
            // Actualizar tooltip
            ActualizarTooltipMesa(mesaActualSeleccionada);
        }
        private void ActualizarTooltipMesa(Mesa mesa)
        {
            if (mesa == null) return;
    
            // Buscar el rectángulo de la mesa en el Canvas
            foreach (var child in SalaCanvas.Children)
            {
                if (child is Rectangle rect && rect.Tag is Mesa m && m.Id == mesa.Id)
                {
                    // Construir tooltip
                    string tooltipText = $"Mesa {mesa.Id}";
    
                    if (mesa.NotasMesa != null && mesa.NotasMesa.Count > 0)
                    {
                        tooltipText += "\n";
                        foreach (var nota in mesa.NotasMesa)
                        {
                            tooltipText += $"\n• {nota}";
                        }
                    }
    
                    rect.ToolTip = tooltipText;
                    break;
                }
            }
        }

        // --- PERSISTENCIA JSON ---
        private void BtnGuardarSesion_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*",
                DefaultExt = "json",
                FileName = $"Sesion_{DateTime.Now:yyyyMMdd_HHmmss}.json"
            };
            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    GuardarSesion(saveDialog.FileName);
                    MessageBox.Show("Sesión guardada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar la sesión:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void BtnCargarSesion_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*",
                DefaultExt = "json"
            };
            if (openDialog.ShowDialog() == true)
            {
                var result = MessageBox.Show("¿Deseas cargar esta sesión? Se perderán los datos actuales no guardados.","Confirmar carga", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        CargarSesion(openDialog.FileName);
                        MessageBox.Show("Sesión cargada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar la sesión:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
        private void GuardarSesion(string rutaArchivo)
        {
            // Crear DTO con los datos actuales
            SesionDTO sesion = new SesionDTO(ListaMesa, MenuPlatos);
    
            // Configurar opciones de serialización
            var settings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,  // JSON legible
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };
    
            // Serializar y guardar
            string jsonString = JsonConvert.SerializeObject(sesion, settings);
            File.WriteAllText(rutaArchivo, jsonString);
        }
        private void CargarSesion(string rutaArchivo)
        {
            // Leer archivo JSON
            string jsonString = File.ReadAllText(rutaArchivo);
    
            // Deserializar
            SesionDTO sesion = JsonConvert.DeserializeObject<SesionDTO>(jsonString);
    
            if (sesion == null)
            {
                throw new Exception("El archivo JSON no contiene datos válidos.");
            }
    
            // Restaurar MenuPlatos
            MenuPlatos = sesion.MenuPlatos ?? new List<Plato>();
    
            // Restaurar ListaMesa
            ListaMesa.Clear();
            if (sesion.Mesas != null)
            {
                foreach (var mesa in sesion.Mesas)
                {
                    ListaMesa.Add(mesa);
                }
            }
    
            // Re-suscribir eventos a las mesas cargadas
            SuscribirseAEventosDeMesas();
    
            // Actualizar UI
            DibujarMesasEnCanvas();
            SeleccionarMesa(null);
    
            // Actualizar ventana secundaria si está abierta
            ventanaSecundariaDetalles?.ActualizarListaMesas();
        }

        private void Salir_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}