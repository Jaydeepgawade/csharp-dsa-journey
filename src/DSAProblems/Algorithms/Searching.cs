namespace DSAProblems.Algorithms;

public static class SearchingAlgorithms
{
    // Linear Search - O(n)
    public static int LinearSearch(int[] arr, int target)
    {
        for (int i = 0; i < arr.Length; i++)
            if (arr[i] == target) return i;
        return -1;
    }

    // Binary Search - O(log n) - requires sorted array
    public static int BinarySearch(int[] arr, int target)
    {
        int low = 0, high = arr.Length - 1;
        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            if (arr[mid] == target) return mid;
            if (arr[mid] < target) low = mid + 1;
            else high = mid - 1;
        }
        return -1;
    }

    // Binary Search Recursive
    public static int BinarySearchRecursive(int[] arr, int target, int low = 0, int? high = null)
    {
        int h = high ?? arr.Length - 1;
        if (low > h) return -1;
        int mid = low + (h - low) / 2;
        if (arr[mid] == target) return mid;
        if (arr[mid] < target) return BinarySearchRecursive(arr, target, mid + 1, h);
        return BinarySearchRecursive(arr, target, low, mid - 1);
    }
}
