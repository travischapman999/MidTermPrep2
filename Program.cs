using System.Diagnostics;
//Tests////////////////////////////////////
int[] ReverseArray1 = [1, 2, 3, 4];
int[] ReverseArray2 = [4, 3, 2, 1];
Reverse(ReverseArray1);
Reverse(ReverseArray2);
int[] SwapArray1 = [1, 2, 3];
int[] SwapArray2 = [1, 2, 3, 4];
Swap(SwapArray1, 0, 2);
Swap(SwapArray2, 1, 2);
Debug.Assert(ArraysAreEqual(SwapArray1, [3, 2, 1]));
Debug.Assert(ArraysAreEqual(SwapArray2, [1, 3, 2, 4]));
Debug.Assert(ArraysAreEqual([1, 2, 3], [1, 2, 3]));
Debug.Assert(ArraysAreEqual([9, 8, 7], [9, 8, 7]));
Debug.Assert(ArraysAreEqual(ReverseArray1, [4, 3, 2, 1]));
Debug.Assert(ArraysAreEqual(ReverseArray2, [1, 2, 3, 4]));
//Main////////////////////////////////////////////////////////////////
int[] MainArray = [10, 9, 8, 7, 6, 5, 4, 3, 2, 1];
Reverse(MainArray);
foreach (int num in MainArray)
{
    Console.Write($"{num} ");
}
//Functions///////////////////////////////////////////////////////////
void Swap(int[] a, int i, int j)
{
    int saved = a[i];
    a[i] = a[j];
    a[j] = saved;
}
void Reverse(int[] a)
{
    int left = 0;
    int right = a.Length - 1;
    while (left < right)
    {
        Swap(a, left, right);
        left++;
        right--;
    }
}
bool ArraysAreEqual(int[] a1, int[] a2)
{
    if (a1.Length == a2.Length)
    {
        int i = 0;
        foreach (int number in a1)
        {
            if (number != a2[i])
            {
                return false;
            }
            i++;
        }
        return true;
    }
    return false;
}