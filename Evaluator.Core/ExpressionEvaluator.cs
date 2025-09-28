namespace Evaluator.Core;

public class ExpressionEvaluator
{
    public static double Evaluate(string infix)
    {
        var postfix = InfixToPostfix(infix);
        return Calulate(postfix);
    }

    private static List<string> Tokenize(string infix)
    {
        var tokens = new List<string>();
        var number = string.Empty;

        foreach (char c in infix)
        {
            if (char.IsDigit(c) || c == '.')
            {
                number += c;
            }
            else if (IsOperator(c) || c == '(' || c == ')')
            {
                if (number != string.Empty)
                {
                    tokens.Add(number);
                    number = string.Empty;
                }
                tokens.Add(c.ToString());
            }
            else if (!char.IsWhiteSpace(c))
            {
                throw new Exception($"Caracter inválido: {c}");
            }
        }

        if (number != string.Empty)
            tokens.Add(number);

        return tokens;
    }

  
    private static string InfixToPostfix(string infix)
    {
        var tokens = Tokenize(infix);
        var stack = new Stack<string>();
        var output = new List<string>();

        foreach (var token in tokens)
        {
            if (double.TryParse(token, out _))
            {
                output.Add(token);
            }
            else if (token == "(")
            {
                stack.Push(token);
            }
            else if (token == ")")
            {
                while (stack.Peek() != "(")
                    output.Add(stack.Pop());
                stack.Pop();
            }
            else if (IsOperator(token[0]))
            {
                while (stack.Count > 0 && PriorityInfix(token[0]) <= PriorityStack(stack.Peek()[0]))
                    output.Add(stack.Pop());
                stack.Push(token);
            }
        }

        while (stack.Count > 0)
            output.Add(stack.Pop());

        return string.Join(" ", output); 
    }

    
    private static double Calulate(string postfix)
    {
        var stack = new Stack<double>();
        var tokens = postfix.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (var token in tokens)
        {
            if (token.Length == 1 && IsOperator(token[0]))
            {
                var op2 = stack.Pop();
                var op1 = stack.Pop();
                stack.Push(Calulate(op1, token[0], op2));
            }
            else
            {
                stack.Push(double.Parse(token, System.Globalization.CultureInfo.InvariantCulture));
            }
        }
        return stack.Peek();
    }

    private static double Calulate(double op1, char item, double op2) => item switch
    {
        '*' => op1 * op2,
        '/' => op1 / op2,
        '^' => Math.Pow(op1, op2),
        '+' => op1 + op2,
        '-' => op1 - op2,
        '%' => op1 % op2,
        _ => throw new Exception("Operador inválido."),
    };


    private static bool IsOperator(char item) =>
        item is '^' or '/' or '*' or '%' or '+' or '-';

    private static int PriorityInfix(char op) => op switch
    {
        '^' => 4,
        '*' or '/' or '%' => 2,
        '-' or '+' => 1,
        '(' => 5,
        _ => throw new Exception("Operador inválido."),
    };

    private static int PriorityStack(char op) => op switch
    {
        '^' => 3,
        '*' or '/' or '%' => 2,
        '-' or '+' => 1,
        '(' => 0,
        _ => throw new Exception("Operador inválido."),
    };
}