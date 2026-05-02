using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Paralel;
    class Program
    {
        class user
        {
            public string fulla { get; set; }
            public string usar { get; set; }
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введите путь к файлу: ");
            string pyt = Console.ReadLine();

            if (!File.Exists(pyt))
            {
                Console.WriteLine("Файл не найден");
                return;
            }

            List<user> usars = File.ReadAllLines(pyt)
                .Select(line =>
                {
                    var chasti = line.Split('-');
                    return new user
                    {
                        fulla = chasti[0].Trim(),
                        usar = chasti[1].Trim()
                    };
                })
                .ToList();

            Console.Write("Ключевое слово: ");
            string klych = Console.ReadLine().ToLower();

            Stopwatch chasistop1 = Stopwatch.StartNew();

            var resyltatLYNQ = usars
                .Where(u => u.fulla.ToLower().Contains(klych) ||
                            u.usar.ToLower().Contains(klych))
                .ToList();

            chasistop1.Stop();

            Stopwatch chasistop2 = Stopwatch.StartNew();

            var resyltatPLYNQ = usars
                .AsParallel()
                .Where(u => u.fulla.ToLower().Contains(klych) ||
                            u.usar.ToLower().Contains(klych))
                .ToList();

            chasistop2.Stop();

            Console.WriteLine("\n================");

            foreach (var u in resyltatLYNQ)
            {
                Console.WriteLine($"{u.fulla} - {u.usar}");
            }

            Console.WriteLine("\n=================");
            Console.WriteLine($"LINQ: {chasistop1.Elapsed}");
            Console.WriteLine($"PLINQ: {chasistop2.Elapsed}");
        }
    }