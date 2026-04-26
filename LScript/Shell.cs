using LScript;
using System;
using System.Diagnostics;
using System.Globalization;

public class Shell
{
    //a = 0; while(a-10000000){a=a+1;}print a;
    //0.18
    //a = 0;b = 0; while(a-10000000){a=a+1;b=b+a;}print b;
    //0.25
    //a = 0;b = 1.0; while(a-10000000){a = a+1;b = b+a;}print b;
    //0.25
    public static void Main(string[] args)
    {
        //Test();

        Tokenizer tokenizer = new Tokenizer();
        Parser parser = new Parser();
        Compiler compiler = new Compiler();
        Interpreter interpreter = new Interpreter();

        while (true)
        {
            Console.Write(">");
            string? line = Console.ReadLine();
            if (line == null) continue;
            if (line.Length == 0) continue;
            List<Token>? tokens = tokenizer.Tokenize(line);
            if (tokens == null) continue;
            List<ASTNode>? nodes = parser.ParseTokens(tokens);
            if (nodes == null) continue;
            Program? program = compiler.Compile(nodes);
            if (program == null) continue;

            long msStart = Stopwatch.GetTimestamp() / (Stopwatch.Frequency / 1000);

            interpreter.LoadProgram(program);
            interpreter.Run();

            long msEnd = Stopwatch.GetTimestamp() / (Stopwatch.Frequency / 1000);

            Console.WriteLine("Execution Time: " + ((msEnd - msStart) / 1000f).ToString("G", CultureInfo.InvariantCulture) + " s");
        }

    }

    private static void Test()
    {
        long msStart = Stopwatch.GetTimestamp() / (Stopwatch.Frequency / 1000);

        int a = 0;
        int b = 0;
        while (a < 10000000)
        {
            a = a + 1;
            b = b + a;
        }
        Console.WriteLine(b);

        long msEnd = Stopwatch.GetTimestamp() / (Stopwatch.Frequency / 1000);

        Console.WriteLine("Execution Time: " + ((msEnd - msStart) / 1000f).ToString("G", CultureInfo.InvariantCulture) + " s");
    }
}