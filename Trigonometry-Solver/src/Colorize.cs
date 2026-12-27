using System;

namespace Trigonometry_Solver;

public static class Colorize
{
  public static void WriteLineColor(ConsoleColor color, Object value)
  {
    ConsoleColor defaultColor = Console.ForegroundColor;

    Console.ForegroundColor = color;
    Console.WriteLine(value);
    Console.ForegroundColor = defaultColor;
  }

  public static String ReadLineColor(ConsoleColor color)
  {
    ConsoleColor defaultColor = Console.ForegroundColor;

    Console.ForegroundColor = color;
    String result = Console.ReadLine() ?? String.Empty;
    Console.ForegroundColor = defaultColor;

    return result;
  }

  public static Char ReadKeyColor(ConsoleColor color)
  {
    ConsoleColor defaultColor = Console.ForegroundColor;

    Console.ForegroundColor = color;
    Char result = Console.ReadKey().KeyChar;
    Console.ForegroundColor = defaultColor;

    return result;
  }
}
