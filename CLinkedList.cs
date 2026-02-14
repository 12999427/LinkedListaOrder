using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace ConsoleApp1
{
    class CLinkedList<T>: IMyList<T>, IEnumerable<T>
    {
        public CNodo<T> head { get; set; }

        public CLinkedList()
        {
            head = null;
        }

       // GetEnumerator() utile per scorrere sequenze(come in foreach)
        public IEnumerator<T> GetEnumerator()
        {           
                CNodo<T> current = this.head;
                while (current != null)
                {
                    yield return current.value;     // restituisco il valore del nodo corrente e quando viene richiesto il valore successivo
                                                    // riprendo da dove si era interrotta (current=current.next). 
                current = current.next;
                }
        }

        /*implementazione "di supporto" per IEnumerable non generica
        public interface IEnumerable<out T> : IEnumerable{ IEnumerator<T> GetEnumerator();}*/
        IEnumerator IEnumerable.GetEnumerator() 
        {
            return GetEnumerator(); 
        }
        
        public void Add(T data)     //aggiungere in coda
        {
           CNodo<T> node = new CNodo<T>(data);   //creo il nodo

            if (head == null)       //LISTA VUOTA
                head = node;
            else
            {
                CNodo<T> node1 = GetLastNode();
                node1.next = node;

               // Console.WriteLine(head.next);
            }
        }
    
        public void Insert(int index, T data)
        {
            CNodo<T> node = new CNodo<T>(data);   //creo il nodo
          
            if (index == 0)     //Inserimento in testa
            {
                node.next = head;
                head = node;
            }
            else if(index<Size())
            {
                CNodo<T> tmp = head;
                for (int i = 0; i < index-1; i++)
                    tmp = tmp.next;
                node.next = tmp.next;
                tmp.next = node;
            }
         }

        public int Size()
        {
            int cont = 0;
            foreach (var el in this)
                cont++;
            return cont;
        }

        public T Search(int index)  //ritorna l'info in posizione index
        {
            CNodo<T> tmp = head;
            for (int i = 0; i < index; i++)
                tmp = tmp.next;
            return tmp.value;
        }
        CNodo<T> GetLastNode()
        {
            CNodo<T> tmp = this.head;
            while (tmp.next != null)
                tmp = tmp.next;
            return tmp;
        }

        public static CLinkedList<T> Join<T>(CLinkedList<T> lista1, CLinkedList<T> lista2)
            where T : IComparable<T>
        {
            CLinkedList<T> val = new();

            int size1 = lista1.Size();
            int size2 = lista2.Size();
            
            int i = 0;
            int j = 0;
            while (i<size1 && j<size2)
            {
                T el1 = lista1.Search(i);
                T el2 = lista2.Search(j);
                
                if (el1.CompareTo(el2) < 0)
                {
                    val.Add(el1);
                    i++;
                }
                else
                {
                    val.Add(el2);
                    j++;
                }
            }

            while (i<size1)
            {
                val.Add(lista1.Search(i));
                i++;
            }

            while (i<size2)
            {
                val.Add(lista2.Search(j));
                j++;
            }

            return val;
        }
    }
}

