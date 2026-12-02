using System.Diagnostics;
using AdventOfCode2026.Lib;

const int WarmupRuns = 3;
const int MeasuredRuns = 5;

IEnumerable<IDay> days = typeof(IDay).Assembly.GetTypes()
	.Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false } && typeof(IDay).IsAssignableFrom(t))
	.Select(CreateDay)
	.OrderBy(day => day.Year).ThenBy(day => day.Day);

foreach (IDay day in days) {
	Console.WriteLine($"=== Day {day.Day} ({day.Year}) ===");
	RunPart("Part 1", day, day.SolvePartOne, ReadInput(day, 1));
	RunPart("Part 2", day, day.SolvePartTwo, ReadInput(day, 2));
	Console.WriteLine();
}

static IDay CreateDay(Type dayType) {
	try {
		return (IDay)Activator.CreateInstance(dayType)!;
	}
	catch (MissingMethodException) {
		throw new InvalidOperationException($"{dayType.FullName} needs a public parameterless constructor to be discovered.");
	}
}

static void RunPart(string label, IDay day, Func<string, string> solve, string input) {
	for (int run = 0; run < WarmupRuns; ++run) {
		solve(input);
	}

	Stopwatch stopwatch = new();
	string result = string.Empty;
	double bestMs = double.MaxValue;
	for (int run = 0; run < MeasuredRuns; ++run) {
		stopwatch.Restart();
		result = solve(input);
		stopwatch.Stop();
		bestMs = Math.Min(bestMs, stopwatch.Elapsed.TotalMilliseconds);
	}

	Console.WriteLine($"{label}: {result} ({FormatDuration(bestMs)} best of {MeasuredRuns})");
}

static string FormatDuration(double milliseconds) => milliseconds switch {
	>= 1000 => $"{milliseconds / 1000.0:0.000}s",
	>= 1 => $"{milliseconds:0.###}ms",
	_ => $"{milliseconds * 1000.0:0.##}µs"
};

static string ReadInput(IDay day, int part) {
	string resourceName = $"AdventOfCode2026.Input._{day.Year}._{day.Day}.{part}.txt";

	using Stream stream = typeof(Program).Assembly.GetManifestResourceStream(resourceName)
		?? throw new InvalidOperationException($"Resource {resourceName} could not be opened.");

	using var reader = new StreamReader(stream);
	return reader.ReadToEnd().ReplaceLineEndings("\n").Trim();
}
