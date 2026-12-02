namespace AdventOfCode2026.Lib;

public class Day02 : IDay<string, int> {
	public int Year => 2026;

	public int Day => 2;

	public string ParseInput(string input) => input;

	private const string _colors = "roygbv";

	private const string _partTwoOrder = "rvbgyo";

	private static int ColorIndex(char color) => _colors.IndexOf(color);
	private static int PartTwoIndex(char color) => _partTwoOrder.IndexOf(color);

	public int PartOne(string input) => input.Aggregate(0, (distance, instruction) =>
		distance + (ColorIndex(instruction) - distance % _colors.Length - 1 + _colors.Length) % _colors.Length + 1);

	public int PartTwo(string input) => PartOne(string.Concat(input.OrderBy(PartTwoIndex)));
}
