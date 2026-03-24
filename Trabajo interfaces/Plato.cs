using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Trabajo_interfaces
{
    public enum Categoria { Primero, Segundo, Postre }

    public class Plato : INotifyPropertyChanged
    {
        private string _nombre;
        private Categoria _categoria;

        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; OnPropertyChanged("Nombre"); }
        }

        public Categoria Categoria
        {
            get { return _categoria; }
            set { _categoria = value; OnPropertyChanged("Categoria"); }
        }
        private decimal _precio;
        public decimal Precio
        {
            get { return _precio; }
            set { _precio = value; OnPropertyChanged("Precio"); }
        }

        public Plato() { }

        public Plato(string nombre, Categoria categoria, decimal precio)
        {
            Nombre = nombre;
            Categoria = categoria;
            Precio = precio;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
