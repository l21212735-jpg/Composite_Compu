using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite_Compu
{
    public abstract class Computadora
    {
        string _nombre;
        public Computadora(string nombre)
        {
            _nombre = nombre;
        }
        public string Nombre
        {
            get { return _nombre; }
        }

        public abstract void AgregarHijo(Computadora c);
        public abstract IList<Computadora> ObtenerHijos();
        public abstract int ObtenerPrecio { get; }
    }
}
