   class Program
{
    public static void Main() {
        int n = int.Parse(Console.ReadLine()); 
        int[] hh = new int [n];
        for (int i=0; i<=n-1; i++){
            hh[i] = int.Parse(Console.ReadLine()); 
             
        }
        
        int[] res = sort(hh);
        
        for (int i=0; i<=res.Length; i++){
            Console.WriteLine(res[i]);
        }
     }

    public static int[] sort(int[] hh) {
        
        int[] temp= new int[hh.Length];
        temp[0] = hh[0];
        int lastPassed= 0; // индекс последней заселенной ячейки в temp 
        for (int i=1; i<=hh.Length-1; i++){
            if (hh[i] >= temp[lastPassed]) {
                temp[lastPassed +1 ] = hh[i]; 
                lastPassed= lastPassed+1;
            }

        }
        int[] res = temp[0..(lastPassed+1)];

        return res;
    }
}