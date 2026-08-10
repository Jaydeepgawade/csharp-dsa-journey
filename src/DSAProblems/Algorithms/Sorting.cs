namespace DSAProblems.Algorithms;

public static class SortingAlgorithms
{
    // Bubble Sort - O(n²)
    public static int[] BubbleSort(int[] arr)
    {
        var a = (int[])arr.Clone();
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
            for (int j = 0; j < n - i - 1; j++)
                if (a[j] > a[j + 1])
                    (a[j], a[j + 1]) = (a[j + 1], a[j]);
        return a;
    }

    // Selection Sort - O(n²)
    public static int[] SelectionSort(int[] arr)
    {
        var a = (int[])arr.Clone();
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int minIdx = i;
            for (int j = i + 1; j < n; j++)
                if (a[j] < a[minIdx]) minIdx = j;
            (a[i], a[minIdx]) = (a[minIdx], a[i]);
        }
        return a;
    }

    // Insertion Sort - O(n²)
    public static int[] InsertionSort(int[] arr)
    {
        var a = (int[])arr.Clone();
        int n = a.Length;
        for (int i = 1; i < n; i++)
        {
            int key = a[i];
            int j = i - 1;
            while (j >= 0 && a[j] > key)
            {
                a[j + 1] = a[j];
                j--;
            }
            a[j + 1] = key;
        }
        return a;
    }

    // Merge Sort - O(n log n)
    public static int[] MergeSort(int[] arr)
    {
        if (arr.Length <= 1) return (int[])arr.Clone();
        int mid = arr.Length / 2;
        var left = MergeSort(arr[..mid]);
        var right = MergeSort(arr[mid..]);
        return Merge(left, right);
    }

    private static int[] Merge(int[] left, int[] right)
    {
        var result = new int[left.Length + right.Length];
        int i = 0, j = 0, k = 0;
        while (i < left.Length && j < right.Length)
            result[k++] = left[i] <= right[j] ? left[i++] : right[j++];
        while (i < left.Length) result[k++] = left[i++];
        while (j < right.Length) result[k++] = right[j++];
        return result;
    }

    // Quick Sort - O(n log n) average
    public static int[] QuickSort(int[] arr)
    {
        var a = (int[])arr.Clone();
        QuickSort(a, 0, a.Length - 1);
        return a;
    }

    private static void QuickSort(int[] a, int low, int high)
    {
        if (low < high)
        {
            int pivot = Partition(a, low, high);
            QuickSort(a, low, pivot - 1);
            QuickSort(a, pivot + 1, high);
        }
    }

    private static int Partition(int[] a, int low, int high)
    {
        int pivot = a[high];
        int i = low - 1;
        for (int j = low; j < high; j++)
            if (a[j] <= pivot)
                (a[++i], a[j]) = (a[j], a[i]);
        (a[i + 1], a[high]) = (a[high], a[i + 1]);
        return i + 1;
    }
}
