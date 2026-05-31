public class LinkedListQueue
{
    private class Node
    {
        public string Data;

        public Node Next;

        public Node(string data)
        {
            Data = data;
            Next = null;
        }
    }

    private Node head;
    private Node tail;
    private int count;

    public LinkedListQueue()
    {
        head=null;
        tail=null;
        count=0;
    }

    public bool IsEmpty()
    {
        return count == 0;
    }

    public int GetCount(){
        return count;
    }

    public void Enqueue(string item)
    {
        Node newNode = new Node (item);
        
        if (IsEmpty())
        {
            head = newNode;
            tail = newNode;
        }
        else 
        {
            tail.Next = newNode;
            tail = newNode;
        }
        
        count ++;
    }


    public string Dequeue()
    {
       if (IsEmpty())
       {
           throw new InvalidOperationException("Cannot dequeue from an empty queue");   
       }
       string dequeueData = head.Data;
       head= head.Next;
       count--;
        
        if (IsEmpty())
        {
            tail=null;
        }
        return dequeueData;
    }


    public string Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Cannot peek at an empty queue");
        }
        return head.Data;
    }



    public string Display()
    {
        if (IsEmpty())
        {
            return "[]";
        }
        Node current =head;
        string result = "[";

        while (current !=null)
        {
            result += current.Data;
            if(current.Next !=null)
            {
                result += ", " ;
            }
            current = current.Next;
        }
        result += "]";
        return result;
    }

    public int GetCapacity()
    {
        return int.MaxValue;
    }
    
    public void Clear()
    {
        head = null;
        tail = null;
        count = 0;
    
    }
    
    
    public bool IsFull()
    {
        return false; 
    }


    public bool Contains (string item)
    {
        Node current = head;
        while(current != null)
        {
            if(current.Data == item)
            {
                return true;
            }
            current= current.Next;
        }
         return false;
    }
    


    public void Reverse()
    {
        Node prev = null;
        Node current = head;
        tail = head;

        while(current != null)
        {
            Node nextNode = current.Next;
            current.Next = prev ;
            prev = current ;
            current = nextNode;

        }
        head = prev;
    }



    public void Interleave()
    {
        if (count < 2)
        {
            return;
        }

        Node slow = head;
        Node fast = head;
        Node prev = null;

        while (fast != null && fast.Next != null)
        {
            prev = slow;
            slow = slow.Next;
            fast = fast.Next.Next;
        }

        prev.Next = null;

        Node firstHalf = head;
        Node secondHalf = slow;

        while (firstHalf != null && secondHalf != null)
        {
            Node temp1 = firstHalf.Next;
            Node temp2 = secondHalf.Next;

            firstHalf.Next = secondHalf;
            if (temp1 == null)
            {
                break;
            }
            secondHalf.Next = temp1;

            firstHalf = temp1;
            secondHalf = temp2;
        }

        

    }
}