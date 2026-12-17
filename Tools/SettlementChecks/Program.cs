using System;
using Ascension.Settlers;
try
{
    if (Array.IndexOf(args,"--balance") >= 0)
    {
        Console.WriteLine(QualityChecks.Balance(args.Length==2 && args[0]=="--balance"?args[1]:"Builds/Production/BalanceDotNet"));
        return;
    }
    if(args.Length==2 && args[0]=="--practice")
    {
        PracticeTrials.Measure(args[1]);
        return;
    }
    if(args.Length==2 && args[0]=="--skills")
    {
        Console.WriteLine(QualityChecks.SkillTrials(args[1]));
        return;
    }
    if (args.Length==2 && args[0]=="--legacy")
    {
        LegacyTrials.Verify(args[1]);
        return;
    }
    if (args.Length==2 && args[0]=="--openings")
    {
        Console.WriteLine(QualityChecks.TrialOpenings(args[1]));
        return;
    }
    if (args.Length==2 && args[0]=="--group")
    {
        Console.WriteLine(QualityChecks.RunGroup(args[1]));
        return;
    }
    Console.WriteLine(QualityChecks.RunAll());
    if (Array.IndexOf(args,"--long") >= 0) Console.WriteLine(QualityChecks.Endurance());
}
catch (Exception error) { Console.Error.WriteLine(error); Environment.ExitCode = 1; }
