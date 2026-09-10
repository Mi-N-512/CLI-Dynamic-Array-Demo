namespace DynamicArray_ClassAct
{
    public class DynamicArray
    {
        //List
        private List<int> num = new List<int>();

        //Indexer
        public int this[int index]
        {
            get
            {
                return num[index];
            }

            set
            {
                num[index] = value;
            }
        }

        public void addElement(int item)
        {
        num.Add(item);
        }

        public int currentCount()
        {
            return (num.Count);
        }


    }//emd of class


    internal class Program
    {
        static void Main(string[] args)
        {
            DynamicArray dynArray = new DynamicArray();
            //add an element
            dynArray.addElement(1);
            dynArray.addElement(2);
            dynArray.addElement(3);

            //display method 
            Console.WriteLine("Current number of elements: " + dynArray.currentCount());

        }
    }//end of class

}//end of namespace
