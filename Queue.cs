using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircularQueue
{
    internal class Queue
    {
        int[] array = new int[10];
        int front;
        int rear;
        public Queue()
        {
            front = -1;
            rear = -1;
        }
        public bool Isfull()
        {
            if ((rear+1)%array.Length == front )
            {
                Console.WriteLine("Queue is Full!");
                return true;
            }
            return false;
        }
        public bool IsEmpty()
        {
            if (front == -1 && rear == -1)
            {
                return true;
            }
            return false;
        }
        public void Enqueue(int x)
        {
            if (Isfull())
            {
                return;
            }
            else if (IsEmpty())
            {
                front = 0;
                rear = 0;
                array[rear] = x;
                Console.WriteLine("{0} is enqueued!", array[rear]);
            }
            else
            {
                rear = (rear + 1)%array.Length;
                array[rear] = x;
                Console.WriteLine("{0} is enqueued!", array[rear]);
            }
        }
        public void Dequeue()
        {
            if (IsEmpty())
            {
                return;
            }
            else if (front == rear)
            {
                Console.WriteLine("{0} is dequeued!", array[front]);
                front = rear = -1;
            }
            else
            {
                Console.WriteLine("{0} is dequeued!", array[front]);
                front = (front + 1) % array.Length;
            }
        }
        public void Display()
        {
            Console.WriteLine("Elements in queue are:");
            int i = front;
            while (true)
            {
                Console.Write(array[i] + " ");
                if (i == rear) break;
                i = (i + 1) % array.Length;
            }
            Console.WriteLine();
        }
        public void Peek()
        {
            Console.WriteLine(array[front]);
        }
    }
}
