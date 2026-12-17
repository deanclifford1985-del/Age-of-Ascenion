using System;
using Ascension.Settlers;
try
{
    if (Array.IndexOf(args,"--balance") >= 0)
    {
        Console.WriteLine(QualityChecks.Balance("Builds/Production/BalanceDotNet"));
        return;
    }
    Console.WriteLine(QualityChecks.RunAll());
    if (Array.IndexOf(args,"--long") >= 0) Console.WriteLine(QualityChecks.Endurance());
}
catch (Exception error) { Console.Error.WriteLine(error); Environment.ExitCode = 1; }
