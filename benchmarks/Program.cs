using BenchmarkDotNet.Running;

// todo: post process results to prettified reports

var summuries = BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);

Console.ReadLine();
