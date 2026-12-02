namespace AdventOfCode2026.Lib;

public class Day01 : IDay<IEnumerable<int>, int> {
	public int Year => 2026;

	public int Day => 1;

	public IEnumerable<int> ParseInput(string input) => input.Split('\n').Select(int.Parse);

	private static int ComputeProduct(IEnumerable<int> input, bool largest) => input
		.GroupBy(x => x)
		.OrderBy(g => largest ? -g.Count() : g.Count())
		.Take(3)
		.Aggregate(1, (product, group) => product * group.Key);

	public int PartOne(IEnumerable<int> input) => ComputeProduct(input, true);

	public int PartTwo(IEnumerable<int> input) => ComputeProduct(input, false);
}
