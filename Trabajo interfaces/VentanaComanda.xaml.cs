using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace Trabajo_interfaces
{
    /// <summary>
    /// Lógica de interacción para VentanaComanda.xaml
    /// </summary>
    public partial class VentanaComanda : Window
    {
        private List<Plato> _menuCompleto;
        private PlatoCantidad _platoSeleccionado = null;
        public ObservableCollection<PlatoCantidad> ComandaTemporal { get; private set; }
        public VentanaComanda(int mesaId, List<Plato> menu, ObservableCollection<PlatoCantidad> comandaActual)
        {
            InitializeComponent();

            _menuCompleto = menu;

            // Clonamos la comanda actual manualmente
            ComandaTemporal = new ObservableCollection<PlatoCantidad>();
            
            if (comandaActual != null)
            {
                foreach (PlatoCantidad item in comandaActual)
                {
                    PlatoCantidad nuevoItem = new PlatoCantidad 
                    { 
                        Plato = item.Plato, 
                        Cantidad = item.Cantidad,
                        NotasPlato = new List<string>()
                    };
        
                    // Copiar notas
                    if (item.NotasPlato != null)
                    {
                        foreach (var nota in item.NotasPlato)
                        {
                            nuevoItem.NotasPlato.Add(nota);
                        }
                    }
        
                    ComandaTemporal.Add(nuevoItem);
                }
            }

            TxtTituloMesa.Text = $"Editando Comanda - Mesa {mesaId}";
            CargarCategorias();
            ActualizarListaVisual();
        }

        private void CargarCategorias()
        {
            CmbCategoria.ItemsSource = Enum.GetValues(typeof(Categoria));
            CmbCategoria.SelectedIndex = 0;
        }

        private void CmbCategoria_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbCategoria.SelectedItem is Categoria catSeleccionada)
            {
                // Creamos una lista nueva para los resultados
                List<Plato> platosFiltrados = new List<Plato>();

                // Recorremos todo el menú con un bucle normal
                foreach (Plato p in _menuCompleto)
                {
                    // Si la categoría coincide, lo añadimos
                    if (p.Categoria == catSeleccionada)
                    {
                        platosFiltrados.Add(p);
                    }
                }

                CmbPlatos.ItemsSource = platosFiltrados;
                CmbPlatos.IsEnabled = true;

                if (platosFiltrados.Count > 0) CmbPlatos.SelectedIndex = 0;
            }
        }

        private void BtnMas_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(TxtCantidad.Text, out int cant))
            {
                TxtCantidad.Text = (cant + 1).ToString();
            }
        }

        private void BtnMenos_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(TxtCantidad.Text, out int cant) && cant > 1)
            {
                TxtCantidad.Text = (cant - 1).ToString();
            }
        }

        // --- CAMBIO 2: Sin .FirstOrDefault() ---
        private void BtnAnadir_Click(object sender, RoutedEventArgs e)
        {
            if (CmbPlatos.SelectedItem is Plato platoSeleccionado)
            {
                int cantidad = int.Parse(TxtCantidad.Text);

                // Variable para guardar el plato si lo encontramos
                PlatoCantidad itemExistente = null;

                // Buscamos manualmente en la lista temporal
                foreach (PlatoCantidad pc in ComandaTemporal)
                {
                    if (pc.Plato.Nombre == platoSeleccionado.Nombre)
                    {
                        itemExistente = pc;
                        break; // Ya lo encontramos, dejamos de buscar
                    }
                }

                if (itemExistente != null)
                {
                    itemExistente.Cantidad += cantidad;
                }
                else
                {
                    ComandaTemporal.Add(new PlatoCantidad { Plato = platoSeleccionado, Cantidad = cantidad, NotasPlato = new List<string>()});
                }
                ActualizarListaVisual();
            }
            else
            {
                MessageBox.Show("Selecciona un plato primero.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ActualizarListaVisual()
        {
            LstPlatosComanda.ItemsSource = null;
            LstPlatosComanda.ItemsSource = ComandaTemporal;
    
            // Calcular y mostrar total
            decimal total = 0;
            foreach (var pc in ComandaTemporal)
            {
                total += pc.TotalLinea;
            }
            TxtTotalComanda.Text = $"Total: {total:F2} €";
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            this.Close();
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }

        // --- NUEVA FUNCIONALIDAD: ELIMINAR PLATO ---

        private void LstPlatosComanda_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            BtnEliminar.IsEnabled = (LstPlatosComanda.SelectedItem != null);
    
            // Actualizar panel de notas
            _platoSeleccionado = LstPlatosComanda.SelectedItem as PlatoCantidad;
    
            if (_platoSeleccionado != null)
            {
                LstNotasPlato.ItemsSource = null;
                LstNotasPlato.ItemsSource = _platoSeleccionado.NotasPlato;
                TxtNuevaNotaPlato.IsEnabled = true;
                TxtNuevaNotaPlato.Text = "";
                BtnAnadirNotaPlato.IsEnabled = true;
            }
            else
            {
                LstNotasPlato.ItemsSource = null;
                TxtNuevaNotaPlato.Text = "Selecciona un plato...";
                TxtNuevaNotaPlato.IsEnabled = false;
                BtnAnadirNotaPlato.IsEnabled = false;
                BtnEliminarNotaPlato.IsEnabled = false;
            }
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (LstPlatosComanda.SelectedItem is PlatoCantidad itemSeleccionado)
            {
                string input = PedirInput(
                    $"Introduce la cantidad a eliminar (Máx: {itemSeleccionado.Cantidad}):",
                    "Eliminar Plato", "1");

                if (int.TryParse(input, out int cantidadEliminar))
                {
                    if (cantidadEliminar <= 0)
                    {
                        MessageBox.Show("La cantidad debe ser mayor que 0.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (cantidadEliminar > itemSeleccionado.Cantidad)
                    {
                        MessageBox.Show($"No puedes eliminar más de {itemSeleccionado.Cantidad} platos.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Lógica de eliminación
                    if (cantidadEliminar == itemSeleccionado.Cantidad)
                    {
                        // Eliminar el item completo
                        ComandaTemporal.Remove(itemSeleccionado);
                    }
                    else
                    {
                        // Reducir la cantidad
                        itemSeleccionado.Cantidad -= cantidadEliminar;
                    }

                    ActualizarListaVisual();
                    BtnEliminar.IsEnabled = false; // Deshabilitar tras acción
                }
                else if (input != null) // Si no es null (cancelar) pero falló el parseo
                {
                    MessageBox.Show("Cantidad no válida.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Helper para InputBox (Copia local para no depender de MainWindow)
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

            btnOk.Click += BtnOk_Click;

            botones.Children.Add(btnOk); botones.Children.Add(btnCancel);
            stack.Children.Add(lbl); stack.Children.Add(txt); stack.Children.Add(botones);
            window.Content = stack;

            window.Loaded += Window_Loaded;

            if (window.ShowDialog() == true)
            {
                return txt.Text;
            }
            return null;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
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
        // --- GESTIÓN DE NOTAS DE PLATO ---
        private void LstNotasPlato_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            BtnEliminarNotaPlato.IsEnabled = (LstNotasPlato.SelectedItem != null);
        }
        private void BtnAnadirNotaPlato_Click(object sender, RoutedEventArgs e)
        {
            if (_platoSeleccionado == null) return;
    
            string nota = TxtNuevaNotaPlato.Text.Trim();
            if (string.IsNullOrEmpty(nota))
            {
                MessageBox.Show("Escribe una nota antes de añadir.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
    
            if (_platoSeleccionado.NotasPlato == null)
            {
                _platoSeleccionado.NotasPlato = new List<string>();
            }
    
            _platoSeleccionado.NotasPlato.Add(nota);
            TxtNuevaNotaPlato.Text = "";
    
            // Refrescar lista
            LstNotasPlato.ItemsSource = null;
            LstNotasPlato.ItemsSource = _platoSeleccionado.NotasPlato;
        }
        private void BtnEliminarNotaPlato_Click(object sender, RoutedEventArgs e)
        {
            if (_platoSeleccionado == null || LstNotasPlato.SelectedItem == null) return;
    
            string notaSeleccionada = LstNotasPlato.SelectedItem.ToString();
            _platoSeleccionado.NotasPlato.Remove(notaSeleccionada);
    
            // Refrescar lista
            LstNotasPlato.ItemsSource = null;
            LstNotasPlato.ItemsSource = _platoSeleccionado.NotasPlato;
    
            BtnEliminarNotaPlato.IsEnabled = false;
        }
    }
}
