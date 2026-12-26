using BenchmarkDotNet.Running;
using Dispatchio.Benchmark;

// BenchmarkDotNet 0.15.8 cannot validate the .NET 11 SDK for out-of-process jobs.
if (Environment.Version.Major == 11 && !args.Contains("--inProcess") && !args.Contains("-i"))
    args = [.. args, "--inProcess"];

BenchmarkSwitcher
    .FromAssembly(typeof(PublishBenchmarks).Assembly)
    .Run(args);