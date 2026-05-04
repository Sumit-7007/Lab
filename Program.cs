namespace LabAssingment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome!\n enter no. of item ");
            int n = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Enter each item MRP");
            int[] arr = new int[n];

            Console.WriteLine("Select Billing Type");
            Console.WriteLine("For BaseBilling : enter 0");
            Console.WriteLine("For Flat RateBilling : enter 1");
            Console.WriteLine("For UsesBsedBilling : enter 2");
            Console.WriteLine("For TieredBilling : enter 3");

            int billtype = Int32.Parse(Console.ReadLine());
            while (billtype > 3 || billtype < 0)
            {
                Console.WriteLine("Invalid!\n ");
                billtype = Int32.Parse(Console.ReadLine());
            }

            int finalDraft=-1;
            if (billtype == 0)
            {
                int sum = 0;
                for (int i = 0; i < n; i++)
                {
                    sum = sum + arr[i];
                }
                finalDraft = sum;

            }
            else if (billtype == 1) {
                int sum = 0;

                for(int i = 0; i < n; i++)
                {
                    sum = sum + arr[i];
                }
                Console.WriteLine("discount applied is 15%");
                Console.WriteLine("orginal" + sum);
                sum = sum - ((sum / 100) * 15);
                Console.WriteLine("after discount" + sum);
                finalDraft= sum;
            
            }
        }
    }
}
