using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fluid_Sim_0._5
{
    internal class QuickSorter
    {
        public QuickSorter()
        {
        }


        public (int pIndex, int cellKey)[] sort((int pIndex, int cellKey)[] input)
        {
            (int pIndex, int cellKey)[] sortedArray = ((int pIndex, int cellKey)[])input.Clone();
            quickSort(sortedArray, 0, input.Length - 1);
            // Debug.WriteLine("Sorted cellKeys");
            return sortedArray;
        }


        public void quickSort((int pIndex, int cellKey)[] array, int min, int max)
        {
            if (min >= max) return;

            int pivot = part(array, min, max);

            quickSort(array, min, pivot - 1);
            quickSort(array, pivot + 1, max);
        }


        public int part((int pIndex, int cellKey)[] array, int min, int max)
        {
            int val = array[max].cellKey;

            int i = min - 1;

            for (int j = min; j < max; j++)
            {
                if (array[j].cellKey < val)
                {
                    i++;
                    swap(array, i, j);
                }
            }
            swap(array, i + 1, max);
            return i + 1;
        }


        public void swap((int pIndex, int cellKey)[] array, int i, int j)
        {
            (int pIndex, int cellKey) temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }
}
