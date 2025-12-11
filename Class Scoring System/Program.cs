Console.Write("Enter student name: ");
        string studentName = Console.ReadLine();

        var scores = new List<int>();
        Console.WriteLine("Enter scores (type 'done' when finished):");

        while (true)
        {
            Console.Write("Score: ");
            string input = Console.ReadLine();

            if (input.ToLower() == "done") break;

            if (int.TryParse(input, out int score))
                scores.Add(score);
            else
                Console.WriteLine("Invalid number. Try again.");
        }

        Console.WriteLine($"\n--- Score Table for {studentName} ---");
        Console.WriteLine("Index\tScore\n----------------");

        int total = 0;
        for (int i = 0; i < scores.Count; i++)
        {
            Console.WriteLine($"{i + 1}\t{scores[i]}");
            total += scores[i];
        }

        Console.WriteLine("----------------");
        Console.WriteLine($"Total Score: {total}");
   