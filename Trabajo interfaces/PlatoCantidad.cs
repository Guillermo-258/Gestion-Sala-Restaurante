using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
namespace Trabajo_interfaces
{
    public class PlatoCantidad : INotifyPropertyChanged
    {
        private Plato _plato;
        private int _cantidad;
        private List<string> _notasPlato;
        public Plato Plato
        {
            get { return _plato; }
            set { _plato = value; OnPropertyChanged("Plato");OnPropertyChanged("TotalLinea"); }
        }
        public int Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; OnPropertyChanged("Cantidad");OnPropertyChanged("TotalLinea"); }
        }
        [JsonIgnore]
        public decimal TotalLinea
        {
            get 
            { 
                if (Plato == null) return 0;
                return Cantidad * Plato.Precio;
            }
        }
        public List<string> NotasPlato
        {
            get { return _notasPlato; }
            set { _notasPlato = value; OnPropertyChanged("NotasPlato"); }
        }
        public PlatoCantidad()
        {
            NotasPlato = new List<string>();
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
