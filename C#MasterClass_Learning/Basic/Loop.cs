using System;

namespace C_MasterClass_Learning.Basic
{
    public class Loop   // public
    {
        public void show()
        {
            string text = "Hello world";

            for(int i=0; i<text.Length; i++)
            {
                Console.WriteLine(text[i]);
            }

            List<int> item = new List<int>();
            item.Add(10); ;
            item.Add(20);
            item.Add(30);

            foreach(var i in item)
            {
                Console.WriteLine(i);
            }
        }
    }
}
