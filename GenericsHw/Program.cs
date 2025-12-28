


/*static class StringExpand
{
    static string R3Letter(this string str)
    {
        return str.Substring(0, 2);
    }
}*/


/*static class IntExpand
{
    static bool Check(this int num)
    {
        return num % 2 == 0;
    }
}*/

/*static class LExpand
{
    static List<int> Add(List<int> nums)
    {
        return nums = new List<int>();
    }
}*/

/*public class Vector3
{
    public float x;
    public float y;
    public float z;
    public Vector3(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }
    
}
public static class Vector3Extensions
    {
        public static Vector3 Manage(this Vector3 v)
        {
            return new Vector3(v.x, v.y+5, v.z);
        }
    }*/

/*using static System.Net.Mime.MediaTypeNames;
Console.WriteLine(StringExpand.R3Letter("hello"));
static class StringExpand
{
    public static string R3Letter(this string str)
    {
        return char.ToUpper(str[0]) + str.Substring(1);
    }
}*/

/*static class FloatExt
{
    public static float RoundUp(this float value)
    {
        return (float)Math.Round(value, 2);
    }
}*/

/*public class GameObject
{
    public bool Active { get; private set; }

    public void SetActive(bool value)
    {
        Active = value;
    }
}*/

/*static class IntArray
{
    public static int SumElems(int[] a)
    {
        int sum = 0;
        for (int i = 0; i < a.Length; i++)
        {
            sum += a[i];
        }
        return sum;
    }
}*/

/*using static System.Net.Mime.MediaTypeNames;
string s = "Hello world";

Console.WriteLine(StringExt.Wordcount(s));
static class StringExt
{
    public static int Wordcount(this string text)
    {
        return text.Length;
    }
    
}*/

/*public struct Vector3
{
    public float x;
    public float y;
    public float z;

    public Vector3(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }
}
public class Transform
{
    public Vector3 position;
}
public static class TransformExtensions
{
    public static void ResetPosition(this Transform t)
    {
        t.position = new Vector3(0, 0, 0);
    }
}*/