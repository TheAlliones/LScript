using LScript;
using System;
using System.Diagnostics;
using System.Globalization;

public class Shell
{
    //def Main(){a = 0; while(a-10000000){a=a+1;}print a;}
    //0.18
    //def Main(){a = 0;b = 0; while(a-10000000){a=a+1;b=b+a;}print b;}
    //0.25
    //def Main(){a = 0;b = 1.0; while(a-10000000){a = a+1;b = b+a;}print b;}
    //0.25
    public static void Main(string[] args)
    {
        //Test();

        Lexer lexer = new Lexer();
        Parser parser = new Parser();
        Compiler compiler = new Compiler();
        Interpreter interpreter = new Interpreter();

        while (true)
        {
            Console.Write(">");
            string? line = Console.ReadLine();
            if (line == null) continue;
            if (line.Length == 0) 
            {
                line = "..\\..\\..\\Script.l";
            }
            if(!File.Exists(line)) continue;
            string content = File.ReadAllText(line);
            List<Token>? tokens = lexer.Tokenize(content);
            if (tokens == null) continue;
            List<ASTNode>? nodes = parser.ParseTokens(tokens);
            if (nodes == null) continue;
            uint[]? program = compiler.Compile(nodes);
            if (program == null) continue;
            Console.WriteLine(string.Join(", ", program));
            long msStart = Stopwatch.GetTimestamp() / (Stopwatch.Frequency / 1000);


            interpreter.LoadProgram(program);
            interpreter.Run();

            long msEnd = Stopwatch.GetTimestamp() / (Stopwatch.Frequency / 1000);

            Console.WriteLine("Execution Time: " + ((msEnd - msStart) / 1000f).ToString("G", CultureInfo.InvariantCulture) + " s");
        }

    }
}