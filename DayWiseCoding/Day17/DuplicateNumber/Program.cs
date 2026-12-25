public class DuplicateNum{
    public static void Main(string[] args){

        int[] arr={10,20,10,20,30,40,50};

        for(int i = 0; i < arr.Length; i++)
        {
            bool Duplicate=false;

            for(int j=0;j<i;j++){

               if( arr[i] == arr[j]){
                    Duplicate=true;
                    break;
                }      
            }

            if (!Duplicate)
            {
                Console.WriteLine(arr[i] + " ");
            }
        }
    }
}