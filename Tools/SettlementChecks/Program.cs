using System;
using Ascension.Settlers;
try
{
    Console.WriteLine(QualityChecks.RunAll());
    if (Array.IndexOf(args,"--long") >= 0) Console.WriteLine(QualityChecks.Endurance());
}
catch (Exception error) { Console.Error.WriteLine(error); Environment.ExitCode = 1; }
