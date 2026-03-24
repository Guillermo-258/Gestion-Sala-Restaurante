using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
namespace Trabajo_interfaces
{
    public enum EstadoMesa { Libre, Reservada, OcupadaSinComanda, OcupadaConComanda }
    public class Mesa : INotifyPropertyChanged
    {
        private int _id;
        private int _maxComensales;
        private int _comensalesActuales;
        private EstadoMesa _estado;
        private ObservableCollection<Comanda> _historialComandas;
        private List<string> _notasMesa;
        public int Id
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged("Id"); }
        }
        public int MaxComensales
        {
            get { return _maxComensales; }
            set { _maxComensales = value; OnPropertyChanged("MaxComensales"); }
        }
        public int ComensalesActuales
        {
            get { return _comensalesActuales; }
            set { _comensalesActuales = value; OnPropertyChanged("ComensalesActuales"); }
        }
        public EstadoMesa Estado
        {
            get { return _estado; }
            set { _estado = value; OnPropertyChanged("Estado"); }
        }
        public ObservableCollection<Comanda> HistorialComandas
        {
            get { return _historialComandas; }
            set { _historialComandas = value; OnPropertyChanged("HistorialComandas"); }
        }
        [JsonIgnore]
        public Comanda ComandaActual
        {
            get
            {
                if (HistorialComandas == null || HistorialComandas.Count == 0)
                    return null;
                return HistorialComandas[HistorialComandas.Count - 1];
            }
        }

        public List<string> NotasMesa
        {
            get { return _notasMesa; }
            set { _notasMesa = value; OnPropertyChanged("NotasMesa"); }
        }
        public Mesa()
        {
            HistorialComandas = new ObservableCollection<Comanda>();
            NotasMesa = new List<string>();
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
