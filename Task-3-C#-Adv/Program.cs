namespace Task_3_C__Adv
{
    internal class Program
    {
        #region Q2
        //public static bool IsBalanced(string str)
        //{
        //    Stack stack = new Stack();

        //    foreach (char ch in str)
        //    {
        //        if (ch == '(' || ch == '{' || ch == '[')
        //        {
        //            stack.Push(ch);
        //        }
        //        else if (ch == ')' || ch == '}' || ch == ']')
        //        {
        //            if (stack.Count == 0) return false;

        //            char open = (char)stack.Pop();

        //            if (!IsMatching(open, ch)) return false;
        //        }
        //    }
        //    return stack.Count == 0;
        //}
        //public static bool IsMatching(char open, char ch)
        //{
        //    return (open == '(' && ch == ')') ||
        //           (open == '{' && ch == '}') ||
        //           (open == '[' && ch == ']');
        //}
        #endregion
        static void Main(string[] args)
        {
            #region Q1
            //Queue q = new Queue();
            //q.Enqueue("a");
            //q.Enqueue("b");
            //q.Enqueue("c");
            //q.Enqueue("d");
            //Console.WriteLine("Queue Before Reverse  ");
            //foreach (var item in q)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("------------------------");

            //string[] arr = new string[10];
            //q.CopyTo(arr, 0);


            //Stack s = new Stack();
            //foreach (var item in arr)
            //{
            //    if (item != null)
            //        s.Push(item);
            //}

            //q.Clear();
            //while (s.Count > 0)
            //{
            //    q.Enqueue(s.Pop());
            //}
            //Console.WriteLine("Queue After Reverse  ");
            //foreach (var item in q)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q2
            //Console.WriteLine("Enter parentheses string:");
            //string input = Console.ReadLine()!;

            //if (IsBalanced(input))
            //    Console.WriteLine("Balanced");
            //else
            //    Console.WriteLine("Not Balanced"); 
            #endregion
        }
    }
}
