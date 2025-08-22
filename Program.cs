using System;
using System.Globalization;
using System.IO;
using static System.Net.Mime.MediaTypeNames;
using System.Diagnostics;
public class Program
{
    public static void Main()
    {
        ReadFolder("C:\\Users\\Sibmag\\Desktop\\Test");
    }

    public static void ReadFolder(string path)
    {
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        int result = 0;
        if (Directory.Exists(path))
        {
            string[] fileEntries = Directory.GetFiles(path);
            Task<int>[] tasks = new Task<int>[fileEntries.Length];
            for(int i = 0; i < fileEntries.Length; i++)
            {
                string fileName = fileEntries[i];
                tasks[i] = Task.Factory.StartNew(() => ReadSpacesInFile(fileName));

            }

            Task.WaitAll(tasks);
            
            foreach(var task in tasks)
            {
                result += task.Result;
            }
        }
        else
        {
            Console.WriteLine("Это не путь к директории");
        }
        Console.WriteLine("Общее количество пробелов " + result);
        stopwatch.Stop();
        Console.WriteLine("Время выполнения " + stopwatch.Elapsed.ToString());
    }

    public static int ReadSpacesInFile(string pathToFile)
    {
        int count = 0;
        if (File.Exists(pathToFile))
        {
            using (StreamReader reader = new StreamReader(pathToFile))
            {
                string? line;
                while((line = reader.ReadLine()) != null)
                {
                    foreach(char ch in line)
                    {
                        if(ch == ' ')
                        {
                            count++;
                        }
                    }
                }
            }
        }
        Console.WriteLine("Количество пробелов в файле: " + pathToFile + " равно " + count);
        return count;
    }
}

