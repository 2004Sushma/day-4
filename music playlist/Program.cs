using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        LinkedList<string> playlist = new LinkedList<string>();
        SortedList<int, string> ratings = new SortedList<int, string>();
        SortedDictionary<string, string> artistSongs = new SortedDictionary<string, string>();

        playlist.AddLast("Song A");
        playlist.AddLast("Song B");
        playlist.AddLast("Song C");

        ratings.Add(5, "Song A");
        ratings.Add(3, "Song B");
        ratings.Add(4, "Song C");

        artistSongs["Artist X"] = "Song A";
        artistSongs["Artist Y"] = "Song B";
        artistSongs["Artist Z"] = "Song C";

        Console.WriteLine("Playlist:");
        foreach (var song in playlist)
        {
            Console.WriteLine(song);
        }

        Console.WriteLine("\nSongs Sorted by Rating:");
        foreach (var item in ratings)
        {
            Console.WriteLine("Rating " + item.Key + ": " + item.Value);
        }

        Console.WriteLine("\nSongs by Artist:");
        foreach (var item in artistSongs)
        {
            Console.WriteLine(item.Key + " -> " + item.Value);
        }

        Console.ReadLine();
    }
}