using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Queue<string> taskQueue = new Queue<string>();
        Stack<string> undoStack = new Stack<string>();
        List<string> allTasks = new List<string>();
        SortedDictionary<int, string> priorityTasks = new SortedDictionary<int, string>();
        HashSet<string> uniqueTasks = new HashSet<string>();

        if (uniqueTasks.Add("Task1"))
        {
            taskQueue.Enqueue("Task1");
            allTasks.Add("Task1");
            priorityTasks[1] = "Task1";
        }

        if (uniqueTasks.Add("Task2"))
        {
            taskQueue.Enqueue("Task2");
            allTasks.Add("Task2");
            priorityTasks[2] = "Task2";
        }

        string executed = taskQueue.Dequeue();
        undoStack.Push(executed);

        Console.WriteLine("Executed Task: " + executed);

        string undone = undoStack.Pop();
        Console.WriteLine("Undo Task: " + undone);

        Console.WriteLine("\nAll Tasks:");
        foreach (var task in allTasks)
        {
            Console.WriteLine(task);
        }

        Console.WriteLine("\nTasks by Priority:");
        foreach (var item in priorityTasks)
        {
            Console.WriteLine("Priority " + item.Key + ": " + item.Value);
        }

        Console.ReadLine();
    }
}
