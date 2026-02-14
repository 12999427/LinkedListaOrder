using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public interface IMyList<T>
    {
        void Add(T data);   //aggiunge in coda
        void Insert(int index, T data); //aggiunge in una qualsiasi pos
                                        //a partire dalla prima
        int Size();

        T Search(int index);

        /*void Remove(int index);

        void RemoveTail();
    
        bool Search(T data);

        bool IsEmpty();

        void Clear();

        T First();

        T Last();
        
        void Sort();*/
    }
}
