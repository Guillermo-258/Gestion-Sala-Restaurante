using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Trabajo_interfaces
{
    internal class SesionDTO
    {
        public List<Mesa> Mesas { get; set; }
        public List<Plato> MenuPlatos { get; set; }
        public SesionDTO()
        {
            Mesas = new List<Mesa>();
            MenuPlatos = new List<Plato>();
        }
        public SesionDTO(ObservableCollection<Mesa> listaMesas, List<Plato> menuPlatos)
        {
            Mesas = new List<Mesa>();
            if (listaMesas != null)
            {
                foreach (var mesa in listaMesas)
                {
                    Mesas.Add(mesa);
                }
            }
            MenuPlatos = new List<Plato>();
            if (menuPlatos != null)
            {
                foreach (var plato in menuPlatos)
                {
                    MenuPlatos.Add(plato);
                }
            }
        }
    }
}