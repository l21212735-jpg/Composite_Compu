using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite_Compu
{
    public class Paquetes : Computadora
    {
        private List<Computadora> _hijos = new List<Computadora>();
        int _precio;
        string _descripcion;

        public Paquetes(string nombre, int precio) : base(nombre)
        {
            _precio = precio;
        }

        public override void AgregarHijo(Computadora c)
        {
            _hijos.Add(c);
        }

        public override IList<Computadora> ObtenerHijos()
        {
            return _hijos.ToArray();
        }

        public override int ObtenerPrecio
        {
            get
            {
                int total = _precio;

                foreach (var item in _hijos)
                {
                    total += item.ObtenerPrecio;
                }

                return total;
            }
        }
    }
}
