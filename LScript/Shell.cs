using LScript;
using System;

public class Shell
{
    public static void Main(string[] args)
    { 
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
            interpreter.LoadProgram(program);
            interpreter.Run();
        }
    }
}