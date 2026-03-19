using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite_Compu
{
    public class Componentes : Computadora
    {
        int _precio;
        public Componentes(string nombre, int precio) : base (nombre)
        {
            _precio = precio;
        }

        public int Precio { get { return _precio; } }

        public override void AgregarHijo(Computadora c)
        {

        }
        public override IList<Computadora> ObtenerHijos()
        {
            return null;
        }
        public override int ObtenerPrecio
        {
            get
            {
                return _precio;
            }
        }
    }
}
