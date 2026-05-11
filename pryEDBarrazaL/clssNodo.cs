using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryEDBarrazaL
{
    internal class clssNodo
    {

        private Int32 cod;
        private String nom;
        private String tra;
        private clssNodo sig;

        public Int32 Cod 
        {
            get { return cod;}
            set { cod = value; }
        }
        public String Nombre
        {
            get { return nom; }
            set { nom = value; }
        }
        public String tramite
        {
            get { return tra; }
            set { tra = value; }
        }
        public clssNodo Sig
        {
            get { return sig; }
            set { sig = value; }
        }
    }
}
