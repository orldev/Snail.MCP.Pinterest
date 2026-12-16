using BenchmarkDotNet.Running;
using Snail.MCP.Pinterest.Benchmarks;

BenchmarkSwitcher.FromAssembly(typeof(DiagnosticsBenchmarks).Assembly).Run(args);
