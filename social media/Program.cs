using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> posts = new List<string>();
        Dictionary<string, int> likes = new Dictionary<string, int>();
        HashSet<int> users = new HashSet<int>();
        Stack<string> actions = new Stack<string>();
        Queue<string> notifications = new Queue<string>();

        users.Add(1);

        posts.Add("Hello World");
        likes["Hello World"] = 50;

        actions.Push("Post Created");
        notifications.Enqueue("New Like Notification");

        Console.WriteLine("Post: " + posts[0]);
        Console.WriteLine("Likes: " + likes["Hello World"]);
        Console.WriteLine("Last Action: " + actions.Pop());
        Console.WriteLine("Notification: " + notifications.Dequeue());

        Console.ReadLine();
    }
}
