namespace esrcizio6_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] vettore1 = { 7, 5, 1, 8, 2, 4 };
            int x = 7, contamaggiore = 0, contaminore = 0;
            for (int i = 0; i < vettore1.Length; i++)
            {
                if (vettore1[i] < x)
                {
                    contaminore = contaminore + 1;
                }
                else
                {
                    contamaggiore = contamaggiore + 1;
                }
            }
            int[] vettore2 = new int[contaminore];
            int[] vettore3 = new int[contamaggiore];
            int indicemaggiore = 0, indiceminore = 0;
            for (int i = 0; i < vettore1.Length; i++)
            {
                if (vettore1[i] < x)
                {
                    vettore2[indiceminore] = vettore1[i];
                    indiceminore = indiceminore + 1;
                }
                else
                {
                    vettore3[indicemaggiore] = vettore1[i];
                    indicemaggiore = indicemaggiore + 1;
                }
            }
            for (int i = 0; i <= vettore2.Length; i++)
            {
                Console.Write($"[{vettore2[i]}]");
            }
            Console.WriteLine();
            for (int i = 0; i <= vettore3.Length; i++)
            {
                Console.Write($"[{vettore3[i]}]");
            }
        }
    }
}

        
    

