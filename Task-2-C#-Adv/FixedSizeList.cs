using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2_C__Adv
{
    internal class FixedSizeList <T>
    {
        public int capacity_of_List { get; set; }

        public FixedSizeList(int CapacityList)
        {
            capacity_of_List = CapacityList;
        }
        public void add(T item, List<T> list)
        {
            if (list.Count < capacity_of_List)
            {
                list.Add(item);
            }
            else
            {
                Console.WriteLine("List is full, cannot add more items.");
            }
        }

        public void get(int index, List<T> list)
        {
            if (index >= 0 && index < list.Count)
            {
                Console.WriteLine($"Item at index {index}: {list[index]}");
            }
            else
            {
                Console.WriteLine("Index out of bounds.");
            }
        }

    }
}
