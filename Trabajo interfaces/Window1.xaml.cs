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
    /// Lógica de interacción para Window1.xaml
    /// </summary>
    public class MesaSelectionChangedEventArgs : EventArgs
    {
        public Mesa MesaSeleccionada { get; set; }
    }

    public partial class Window1 : Window
    {
        private ObservableCollection<Mesa> _listaMesasPrincipal;

        // Evento que se dispara cuando el usuario selecciona una mesa en esta ventana (Secondary -> Main)
        public event EventHandler<MesaSelectionChangedEventArgs> MesaSeleccionadaCambio;

        // Flag para evitar que la selección externa (Main -> Secondary) dispare un evento de vuelta (Secondary -> Main),
        // previniendo así un bucle infinito de comunicación.
        private bool _ignorandoSeleccion = false;

        public Window1()
        {
            InitializeComponent();
            this.Closing += VentanaSecundaria_Closing;
        }

        public void SetDataSource(ObservableCollection<Mesa> listaMesas)
        {
            _listaMesasPrincipal = listaMesas;
            MesasListView.ItemsSource = _listaMesasPrincipal;
        }

        // --- MÉTODO NUEVO QUE FALTABA ---
        // Permite deseleccionar visualmente la lista desde la ventana principal (al clicar en el fondo del mapa)
        public void LimpiarSeleccion()
        {
            _ignorandoSeleccion = true; // Evitamos disparar eventos de vuelta
            MesasListView.SelectedItem = null;
            ActualizarDetalleComanda(null);
            _ignorandoSeleccion = false;
        }

        /// <summary>
        /// Método para seleccionar una mesa en la lista por orden de la ventana principal (Main -> Secondary).
        /// Permite la sincronización desde el canvas principal a la lista detallada.
        /// </summary>
        public void SeleccionarMesaDesdeFuera(Mesa mesa)
        {
            // Si nos pasan null, usamos el método de limpiar
            if (mesa == null)
            {
                LimpiarSeleccion();
                return;
            }

            // Solo actualizamos si la mesa es diferente a la ya seleccionada
            if (MesasListView.SelectedItem == mesa) return;

            _ignorandoSeleccion = true; // Empieza a ignorar el evento de selección

            MesasListView.SelectedItem = mesa;
            MesasListView.ScrollIntoView(mesa); // Mueve el scroll para que la mesa sea visible

            _ignorandoSeleccion = false; // Deja de ignorar el evento de selección

            // Forzamos la actualización visual de la comanda aquí.
            ActualizarDetalleComanda(mesa);
        }

        /// <summary>
        /// Refresca el listado de mesas tras una operación en MainWindow (ej. ocupar/liberar).
        /// </summary>
        public void ActualizarListaMesas()
        {
            // 1. Levantar el escudo: "No avises a nadie de lo que voy a hacer ahora"
            _ignorandoSeleccion = true;

            try
            {
                // 2. Guardar ID seleccionado para restaurarlo después del refresco
                int idSeleccionado = -1;
                if (MesasListView.SelectedItem is Mesa m) idSeleccionado = m.Id;

                // 3. Refrescar la lista (Esto dispara SelectionChanged=null internamente, pero lo ignoraremos)
                MesasListView.ItemsSource = null;
                MesasListView.ItemsSource = _listaMesasPrincipal;

                // 4. Restaurar selección
                if (idSeleccionado != -1)
                {
                    Mesa mesa = null;
                    foreach (var me in _listaMesasPrincipal)
                    {
                        if (me.Id == idSeleccionado)
                        {
                            mesa = me;
                            break;
                        }
                    }
                    if (mesa != null)
                    {
                        MesasListView.SelectedItem = mesa;
                        ActualizarDetalleComanda(mesa);
                    }
                }
                else
                {
                    ActualizarDetalleComanda(null);
                }
            }
            finally
            {
                // 5. Bajar el escudo: "Ya he terminado, vuelve a la normalidad"
                _ignorandoSeleccion = false;
            }
        }

        /// <summary>
        /// Controla la selección en el ListView de Mesas por parte del usuario.
        /// </summary>
        private void MesasListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Mesa mesaSeleccionada = MesasListView.SelectedItem as Mesa;

            // 1. Actualizamos la parte visual de la propia ventana (Comanda y Totales)
            ActualizarDetalleComanda(mesaSeleccionada);

            // 2. DISPARAMOS EL EVENTO (Avisamos a MainWindow)
            if (!_ignorandoSeleccion)
            {
                // Solo si el cambio ha sido iniciado por el usuario (click en la lista)
                MesaSelectionChangedEventArgs args = new MesaSelectionChangedEventArgs();
                args.MesaSeleccionada = mesaSeleccionada;

                // Dispara el evento, si hay algún suscriptor (MainWindow)
                MesaSeleccionadaCambio?.Invoke(this, args);
            }
        }

        /// <summary>
        /// Método auxiliar para actualizar la lista de Comanda y el total de platos.
        /// </summary>
        private void ActualizarDetalleComanda(Mesa mesaSeleccionada)
        {
            if (mesaSeleccionada != null && mesaSeleccionada.ComandaActual != null &&
                (mesaSeleccionada.Estado == EstadoMesa.OcupadaSinComanda || mesaSeleccionada.Estado == EstadoMesa.OcupadaConComanda))
            {
                ComandaListView.ItemsSource = mesaSeleccionada.ComandaActual.ListaPlatos;
                int totalPlatos = 0;
                foreach (var pc in mesaSeleccionada.ComandaActual.ListaPlatos)
                {
                    totalPlatos += pc.Cantidad;
                }
                TotalPlatosTextBlock.Text = totalPlatos.ToString();
            }
            else
            {
                // Limpiar si no hay mesa o la mesa no tiene comanda activa/válida
                ComandaListView.ItemsSource = null;
                TotalPlatosTextBlock.Text = "0";
            }
        }

        /// <summary>
        /// Oculta la ventana en lugar de cerrarla para mantener la instancia viva.
        /// </summary>
        private void VentanaSecundaria_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true; // Cancela el cierre real
            this.Hide();     // Solo oculta la ventana
        }
    }
}
