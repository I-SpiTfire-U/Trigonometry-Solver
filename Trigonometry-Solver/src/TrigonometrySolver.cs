using System;

namespace Trigonometry_Solver;

public class TrigonometrySolver
{
  private const Single DivideByPI = 57.2957795130823f;
  private const Single DivideBy180 = 0.0174532925199433f;

  public static void Run()
  {
    while (true)
    {
      TriangleType triangleType = (TriangleType)UserInput.GetMenuInput("Triangle Type:", ["Right Angle", "Isosceles"]);
      SolvingOption solvingOption = (SolvingOption)UserInput.GetMenuInput("Solving For:", ["Side", "Angle"]);

      Double result;
      switch (triangleType)
      {
        case TriangleType.RightAngle:
          PrintRightAngleTriangleHint();
          result = SolveRightAngleTriangle(solvingOption, (TrigFunction)UserInput.GetMenuInput("Function:", ["Sine", "Cosine", "Tangent"]));
          break;

        case TriangleType.Isosceles:
          PrintIsoscelesTriangleHint();
          result = SolveIsoscelesTriangle(solvingOption, (TrigLawFunction)UserInput.GetMenuInput("Function:", ["Sine Law", "Cosine Law"]));
          break;

        default:
          result = 0;
          break;
      }

      Console.Write("Result: ");
      Colorize.WriteLineColor(ConsoleColor.DarkYellow, result);
      _ = Console.ReadKey();

      Console.Clear();
    }
  }

  public static void PrintRightAngleTriangleHint()
  {
    Colorize.WriteLineColor(ConsoleColor.Magenta,
      "+-----------+-----------------+---------------------------------------+---------------+\n" +
      "| Sides:    | Angles:         | Finding Sides:                        | SOH = Opp/Hyp |\n" +
      "| --------- | --------------- | ------------------------------------- | CAH = Adj/Hyp |\n" +
      "| X = Angle | X = Top Side    | Reg = func(angle) * side  < [X/Value] | TOA = Opp/Adj |\n" +
      "| Z = Side  | Z = Bottom Side | Inv = side / func(angle)  < [Value/X] |               |\n" +
      "+-----------+-----------------+---------------------------------------+---------------+\n"
    );
  }

  public static void PrintIsoscelesTriangleHint()
  {
    Colorize.WriteLineColor(ConsoleColor.Magenta,
      "+----------------+-----------------+------------------+-------------------+\n" +
      "| Sine Law Side: | Sine Law Angle: | Cosine Law Side: | Cosine Law Angle: |\n" +
      "| -------------- | --------------- | ---------------- | ----------------- |\n" +
      "| X = Angle A    | X = Angle A     | X = Side A       | X = Side A        |\n" +
      "| Y = Angle B    | Y = Side A      | Y = Side B       | Y = Side B        |\n" +
      "| Z = Side A     | Z = Side B      | Z = Angle C      | Z = Side C        |\n" +
      "+----------------+-----------------+------------------+-------------------+\n"
    );
  }

  private static Double SolveRightAngleTriangle(SolvingOption solvingOption, TrigFunction trigFunction)
  {
    Single x = UserInput.GetValidFloatInput("X");
    Single z = UserInput.GetValidFloatInput("Z");

    if (solvingOption == SolvingOption.Angle)
    {
      return GetCalculatedAngle(x, z, trigFunction) * DivideByPI;
    }

    Boolean useInverseCalculation = UserInput.GetValidBooleanInput("Use Inverse Calculation");
    return GetCalculatedSide(ConvertToDegrees(x), z, trigFunction, useInverseCalculation);
  }

  private static Double SolveIsoscelesTriangle(SolvingOption solvingOption, TrigLawFunction trigLawFunction)
  {
    Single x = UserInput.GetValidFloatInput("X");
    Single y = UserInput.GetValidFloatInput("Y");
    Single z = UserInput.GetValidFloatInput("Z");

    return trigLawFunction == TrigLawFunction.SineLaw
      ? SolveWithSineLaw(x, y, z, solvingOption)
      : SolveWithCosineLaw(x, y, z, solvingOption);
  }

  private static Double SolveWithSineLaw(Single x, Single y, Single z, SolvingOption solvingOption) => solvingOption == SolvingOption.Side
    ? Math.Sin(ConvertToDegrees(y)) * z / Math.Sin(ConvertToDegrees(x))
    : Math.Asin(Math.Sin(ConvertToDegrees(x)) / y * z) * DivideByPI;

  private static Double SolveWithCosineLaw(Single x, Single y, Single z, SolvingOption solvingOption) => solvingOption == SolvingOption.Side
    ? Math.Sqrt((x * x) + (y * y) - (2 * x * y * Math.Cos(ConvertToDegrees(z))))
    : Math.Acos(((x * x) + (y * y) - (z * z)) / (2 * x * y)) * DivideByPI;

  private static Double GetCalculatedSide(Single angle, Single side, TrigFunction trigFunction, Boolean useInverseCalculation) => useInverseCalculation
    ? trigFunction switch
      {
        TrigFunction.Sine => side / Math.Sin(angle),
        TrigFunction.Cosine => side / Math.Cos(angle),
        TrigFunction.Tangent => side / Math.Tan(angle),
        _ => 0
      }
    : trigFunction switch
      {
        TrigFunction.Sine => side * Math.Sin(angle),
        TrigFunction.Cosine => side * Math.Cos(angle),
        TrigFunction.Tangent => side * Math.Tan(angle),
        _ => 0
      };

  private static Double GetCalculatedAngle(Single side1, Single side2, TrigFunction trigFunction) => trigFunction switch
  {
    TrigFunction.Sine => Math.Asin(side1 / side2),
    TrigFunction.Cosine => Math.Acos(side1 / side2),
    TrigFunction.Tangent => Math.Atan(side1 / side2),
    _ => 0
  };

  private static Single ConvertToDegrees(Single value) =>
    value * DivideBy180;
}
