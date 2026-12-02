using AdventOfCode2026.Lib;

namespace AdventOfCode2026.Tests;

public class Day02Tests {
	readonly Day02 _day = new();

	[Theory]
	[InlineData(["obbvb", 16])]
	[InlineData(["roygbv", 11])]
	[InlineData(["vbgyor", 30])]
	[InlineData(["vvvvvv", 35])]
	public void PartOne_ReturnsExpectedResult(string input, int expectedResult) {
		Assert.Equal(expectedResult, _day.PartOne(input));
	}

	[Theory]
	[InlineData(["rybryb", 32])]
	[InlineData(["vrvbvg", 33])]
	[InlineData(["groovyyoyo", 55])]
	[InlineData(["roygbvroygbvroygbv", 103])]
	public void PartTwo_ReturnsExpectedResult(string input, int expectedResult) {
		Assert.Equal(expectedResult, _day.PartTwo(input));
	}
}
