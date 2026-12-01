using AdventOfCode2026.Lib;

namespace AdventOfCode2026.Tests;

public class Day01Tests {
	const string _input =
		"""
		57
		57
		55
		57
		76
		78
		57
		45
		43
		78
		43
		76
		43
		78
		57
		45
		57
		76
		43
		43
		76
		""";

	readonly Day01 _day = new();

	[Fact]
	public void PartOne_ReturnsExpectedResult() {
		Assert.Equal(186276, _day.PartOne(_day.ParsePartOneInput(_input)));
	}

	[Fact]
	public void PartTwo_ReturnsExpectedResult() {
		Assert.Equal(193050, _day.PartTwo(_day.ParsePartTwoInput(_input)));
	}
}
