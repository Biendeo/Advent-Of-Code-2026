namespace AdventOfCode2026.Lib;

public class Day01 : IDay<IEnumerable<int>, int, IEnumerable<int>, int> {
	public int Year => 2026;

	public int Day => 1;

	public IEnumerable<int> ParsePartOneInput(string input) => input.Split(Environment.NewLine).Select(int.Parse);
	public string FormatPartOneOutput(int output) => output.ToString();

	public int PartOne(IEnumerable<int> input) {
		Dictionary<int, int> d = new();
		foreach (int i in input) {
			d[i] = d.GetValueOrDefault(i, 0) + 1;
		}
		return d.OrderByDescending(kv => kv.Value).Take(3).Aggregate(1, (a, kv) => a * kv.Key, a => a);
	}

	public IEnumerable<int> ParsePartTwoInput(string input) => input.Split(Environment.NewLine).Select(int.Parse);
	public string FormatPartTwoOutput(int output) => output.ToString();

	public int PartTwo(IEnumerable<int> input) {
		Dictionary<int, int> d = new();
		foreach (int i in input) {
			d[i] = d.GetValueOrDefault(i, 0) + 1;
		}
		return d.OrderBy(kv => kv.Value).Take(3).Aggregate(1, (a, kv) => a * kv.Key, a => a);
	}
}
