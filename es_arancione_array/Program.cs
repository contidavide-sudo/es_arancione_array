namespace es_arancione_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] v1 = { 5, 7, 9, 10};
            int[] v2 = { 5, 6, 7, 9, 10};
            int[] vRis = new int[v1.Length + v2.Length];

            for(int i=0; i<v1.Length; i++)
            {
                vRis[i] = v1[i];
            }

            for(int i=v1.Length; i<vRis.Length; i++)
            {
                vRis[i] = v2[i - v1.Length];
            }

            for(int i=0; i<vRis.Length; i++)
            {
                Console.Write($"[{vRis[i]}]");
            }
        }
    }
}
