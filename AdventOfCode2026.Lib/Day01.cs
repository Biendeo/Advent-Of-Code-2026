namespace AdventOfCode2026.Lib;

public class Day01 : IDay<IEnumerable<int>, int, IEnumerable<int>, int> {
	public int Year => 2026;

	public int Day => 1;

	private static int ComputeProduct(IEnumerable<int> input, bool largest) => input
		.GroupBy(x => x)
		.OrderBy(g => largest ? -g.Count() : g.Count())
		.Take(3)
		.Aggregate(1, (product, kv) => product * kv.Key);

	public IEnumerable<int> ParsePartOneInput(string input) => input.Split(Environment.NewLine).Select(int.Parse);
	public string FormatPartOneOutput(int output) => output.ToString();

	public int PartOne(IEnumerable<int> input) => ComputeProduct(input, true);

	public IEnumerable<int> ParsePartTwoInput(string input) => input.Split(Environment.NewLine).Select(int.Parse);
	public string FormatPartTwoOutput(int output) => output.ToString();

	public int PartTwo(IEnumerable<int> input) => ComputeProduct(input, false);
}
