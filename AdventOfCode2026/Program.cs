using AdventOfCode2026.Lib;

static string ReadEmbeddedText(string resourceName) {
	using Stream stream = typeof(Program).Assembly.GetManifestResourceStream(resourceName)
		?? throw new FileNotFoundException($"Embedded resource not found: {resourceName}");

	using var reader = new StreamReader(stream);
	return reader.ReadToEnd();
}

IEnumerable<IDay> days = typeof(Day01).Assembly.GetTypes()
	.Where(t => t is { IsClass: true, IsAbstract: false } && t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDay<,,,>)))
	.Select(dayType => (IDay)Activator.CreateInstance(dayType)!)
	.OrderBy(d => d.Year * 25 + d.Day);

foreach (IDay day in days) {
	Console.WriteLine($"Day {day.Day} {day.Year}");

	Console.Write("Part 1 - ");
	string partOneInput = ReadEmbeddedText($"AdventOfCode2026.Input._{day.Year}._{day.Day}.1.txt");
	(string partOneResult, long partOneDurationMs) = day.PartOneTimedFormatted(partOneInput.Trim());
	Console.WriteLine($"{partOneDurationMs}ms");
	Console.WriteLine(partOneResult);
	Console.WriteLine();

	Console.Write("Part 2 - ");
	string partTwoInput = ReadEmbeddedText($"AdventOfCode2026.Input._{day.Year}._{day.Day}.2.txt");
	(string partTwoResult, long partTwoDurationMs) = day.PartTwoTimedFormatted(partTwoInput.Trim());
	Console.WriteLine($"{partTwoDurationMs}ms");
	Console.WriteLine(partTwoResult);
	Console.WriteLine();
}
