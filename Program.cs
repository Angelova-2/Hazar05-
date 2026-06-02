namespace Hazar05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
        }
            public class ArrayStack<T>
         {
            private T[] elements;
            public int Count { get; private set; }
            private const int InitialCapacity = 16;
            public ArrayStack(int capacity = InitialCapacity)
            {
                this.elements = new T[capacity];
                this.Count = 0;
            }
            public void Push(T element)
            {
                if (this.Count == this.elements.Length)
                {
                    Grow();
                }
                this.elements[this.Count] = element;
                this.Count++;
            }
            public T Pop()
            {
                if (this.Count == 0)
                {
                    throw new InvalidOperationException();
                }
                this.Count--;
                return this.elements[this.Count];
            }
            public T[] ToArray()
            {
                T[] result = new T[this.Count];
                for (int i = 0; i < this.Count; i++)
                {
                    result[i] = this.elements[i];
                }
                return result;
            }
            private void Grow()
            {
                T[] newElements = new T[this.elements.Length*2];
                for(int i = 0; i < this.Count; i++)
                {
                    this.elements[i] = newElements[i];
                }
                this.elements = newElements;
            }
         }
    }
    
    
}
    

