using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_MasterClass_Learning.Advanced
{    
    class Box<T>
    {
         private T _value;

        public void Add(T value) {
            _value = value;

        }
        public T Get()
        {
            return _value;
        }
        
    }
    public class Generic
    {
       public  void Run5()
        {
            Box<int> box = new Box<int>();
            box.Add(100);

            Console.WriteLine(box.Get());

            Box<String> box2 = new Box<String>();
            box2.Add("hello");

            Console.WriteLine(box2.Get());
        }
    }
}
