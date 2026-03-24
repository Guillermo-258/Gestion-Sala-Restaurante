using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
namespace Trabajo_interfaces
{
    public class Comanda : INotifyPropertyChanged
    {
        private ObservableCollection<PlatoCantidad> _listaPlatos;
        public ObservableCollection<PlatoCantidad> ListaPlatos
        {
            get { return _listaPlatos; }
            set
            {
                _listaPlatos = value;
                OnPropertyChanged("ListaPlatos");
                OnPropertyChanged("Total");
            }
        }
        [JsonIgnore]
        public decimal Total
        {
            get
            {
                if (ListaPlatos == null) return 0;
                decimal total = 0;
                foreach (var pc in ListaPlatos)
                {
                    total += pc.TotalLinea;
                }
                return total;
            }
        }
        public Comanda()
        {
            ListaPlatos = new ObservableCollection<PlatoCantidad>();
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
