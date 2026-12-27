using System;

namespace Trigonometry_Solver;

public static class UserInput
{
  public static Boolean GetValidBooleanInput(String prompt)
  {
    while (true)
    {
      Console.Write($"{prompt} [Y/N] > ");
      Char input = Colorize.ReadKeyColor(ConsoleColor.Cyan);
      input = Char.ToLower(input);
      Console.WriteLine();
      Boolean inputIsY = input == 'y';
      if (inputIsY || input == 'n')
      {
        return inputIsY;
      }
      Colorize.WriteLineColor(ConsoleColor.Red, "Input must be either 'y' or 'n'.");
    }
  }

  public static String GetValidStringInput(String prompt)
  {
    while (true)
    {
      Console.Write($"{prompt} > ");
      String input = Colorize.ReadLineColor(ConsoleColor.Cyan);
      if (!String.Equals(input, String.Empty))
      {
        return input;
      }
      Colorize.WriteLineColor(ConsoleColor.Red, "Input can not be null or blank.");
    }
  }

  public static Single GetValidFloatInput(String prompt)
  {
    while (true)
    {
      Console.Write($"{prompt} > ");
      String input = Colorize.ReadLineColor(ConsoleColor.Cyan);
      if (String.Equals(input, String.Empty))
      {
        Colorize.WriteLineColor(ConsoleColor.Red, "Input can not be null or blank.");
        continue;
      }
      if (Single.TryParse(input, out Single result))
      {
        return result;
      }
      Colorize.WriteLineColor(ConsoleColor.Red, "Input must be a valid decimal number.");
    }
  }

  public static Int32 GetMenuInput(String title, String[] options)
  {
    Console.WriteLine(title);
    PrintMenuOptions(options);

    while (true)
    {
      Console.Write($"> ");
      String input = Colorize.ReadLineColor(ConsoleColor.Cyan);
      if (String.Equals(input, string.Empty))
      {
        Colorize.WriteLineColor(ConsoleColor.Red, "Input can not be null or blank.");
        continue;
      }
      if (!Int32.TryParse(input, out Int32 index))
      {
        Colorize.WriteLineColor(ConsoleColor.Red, "Input must be a valid number.");
        continue;
      }
      if (index >= 0 && index < options.Length)
      {
        Console.Clear();
        return index;
      }

      Colorize.WriteLineColor(ConsoleColor.Red, $"Selected option must be between '0' and '{options.Length}'.");
    }
  }

  private static void PrintMenuOptions(String[] options)
  {
    for (Int32 i = 0; i < options.Length; i++)
    {
      Console.Write($"[{i}] ");
      Colorize.WriteLineColor(ConsoleColor.Green, options[i]);
    }
  }
}
