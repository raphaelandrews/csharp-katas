namespace Katas;

public static class Sorter
{
    public static void Quicksort<T>(T[] array) where T : IComparable<T>
    {
        Quicksort(array, 0, array.Length - 1);
    }

    private static void Quicksort<T>(T[] array, int low, int high) where T : IComparable<T>
    {
        if (low >= high)
            return;

        int pivotIndex = Partition(array, low, high);
        Quicksort(array, low, pivotIndex - 1);
        Quicksort(array, pivotIndex + 1, high);
    }

    private static int Partition<T>(T[] array, int low, int high) where T : IComparable<T>
    {
        var pivot = array[high];
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            if (array[j].CompareTo(pivot) <= 0)
            {
                i++;
                (array[i], array[j]) = (array[j], array[i]);
            }
        }

        i++;
        (array[i], array[high]) = (array[high], array[i]);
        return i;
    }
}
