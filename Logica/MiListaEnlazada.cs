using System;
using System.Collections.Generic;
using System.Text;

namespace EDD_ListaEnlazada_PinedaFernandezDelCastilloFrancisco.Logica
{
   
        public class MiListaEnlazada
        {
            
            private Nodo _inicio;
            private Nodo _fin;
            private int _cantidad;

        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }
            public bool EstaVacia => _cantidad == 0;
            public int Cantidad => _cantidad;
        }
    
}

