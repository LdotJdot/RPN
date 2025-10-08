using System;
using System.Collections.Generic;

class Program
{
    // 定义操作符优先级
    private static Dictionary<char, int> operatorPrecedence = new()
    {
        {'+', 1},
        {'-', 1},
        {'*', 2},
        {'/', 2},
        {'^', 3},
        {'(', 0},
        {')', 0}
    };

    // 判断是否是操作符
    private static bool IsOperator(char c)
    {
        return operatorPrecedence.ContainsKey(c);
    }

    private static int GetPrecedence(char c)
    {
        return operatorPrecedence[c];
    }

    // 转换中缀表达式为逆波兰式
    public static List<string> InfixToPostfix(string expression)
    {
        Stack<char> operatorStack = new Stack<char>();
        List<string> outputList = new List<string>();

        foreach (char c in expression)
        {
            if (char.IsDigit(c)) // 如果是数字，直接输出
            {
                outputList.Add(c.ToString());
            }
            else if (c == '(') // 左括号，直接压入栈
            {
                operatorStack.Push(c);
            }
            else if (c == ')') // 右括号，弹出操作符直到遇到左括号
            {
                while (operatorStack.Count > 0 && operatorStack.Peek() != '(')
                {
                    outputList.Add(operatorStack.Pop().ToString());
                }
                if (operatorStack.Count > 0 && operatorStack.Peek() == '(')
                {
                    operatorStack.Pop(); // 弹出左括号
                }
            }
            else if (IsOperator(c)) // 操作符
            {
                while (operatorStack.Count > 0 && GetPrecedence(operatorStack.Peek()) >= GetPrecedence(c))
                {
                    outputList.Add(operatorStack.Pop().ToString());
                }
                operatorStack.Push(c);
            }
        }

        // 将栈中剩余的操作符依次弹出并输出
        while (operatorStack.Count > 0)
        {
            outputList.Add(operatorStack.Pop().ToString());
        }

        return outputList;
    }

    static void Main()
    {
        string expression = Console.ReadLine();
        List<string> postfix = InfixToPostfix(expression);

        Console.WriteLine("逆波兰式（后缀表达式）:");
        foreach (var token in postfix)
        {
            Console.Write(token + " ");
        }
        Console.WriteLine();
        Console.WriteLine(EvaluatePostfix(postfix));
    }

    // 计算逆波兰式（后缀表达式）的值
    public static double EvaluatePostfix(IList<string> postfix)
    {
        Stack<double> stack = new Stack<double>();

        foreach (string token in postfix)
        {
            if (double.TryParse(token, out double number)) // 如果是数字，压入栈
            {
                stack.Push(number);
            }
            else // 如果是操作符
            {
                double b = stack.Pop(); // 弹出第二个操作数
                double a = stack.Pop(); // 弹出第一个操作数

                switch (token)
                {
                    case "+":
                        stack.Push(a + b);
                        break;
                    case "-":
                        stack.Push(a - b);
                        break;
                    case "*":
                        stack.Push(a * b);
                        break;
                    case "^":
                        stack.Push(Math.Pow(a,b));
                        break;
                    case "/":
                        if (b == 0)
                            throw new DivideByZeroException("除数不能为零");
                        stack.Push(a / b);
                        break;
                    default:
                        throw new ArgumentException("无效的操作符: " + token);
                }
            }
        }

        return stack.Pop(); // 栈中剩下的最后一个元素就是结果
    }
}