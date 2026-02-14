using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            CLinkedList<int> lista = new CLinkedList<int>();
            lista.Add(-5);
            lista.Add(3);
            lista.Add(6);
            lista.Add(10);
            lista.Add(20);
            lista.Add(50);
            lista.Add(51);

            stampa(lista, "lista 1");
            
            CLinkedList<int> lista2 = new CLinkedList<int>();
            lista2.Add(-6);
            lista2.Add(4);
            lista2.Add(7);
            lista2.Add(20);
            lista2.Add(52);

            stampa(lista2, "lista 2");
            
            CLinkedList<int> unite = CLinkedList<int>.Join(lista, lista2);

            stampa(unite, "unite");
        }

        public static void stampa(CLinkedList<int> l, string msg = "")
        { 
            Console.Write(msg + "=> ");
           for(int i=0;i<l.Size();i++)
                Console.Write(l.Search(i)+"\t");
            Console.Write("\n");
        }
    }
}
