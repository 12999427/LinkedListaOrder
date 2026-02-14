using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    class CNodo<T>
    {
        public T value { get; set; }
        public CNodo<T> next { get; set; }  // contiene l’indirizzo del prossimo nodo in memoria.


        public CNodo(T data)
        {
            value = data;
            next = null;    
        }
    }
}
