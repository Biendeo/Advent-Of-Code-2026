namespace AdventOfCode2026.Lib;

public interface IDay {
	int Year { get; }
	int Day { get; }

	string SolvePartOne(string input);
	string SolvePartTwo(string input);
}

public interface IDay<TIn, TOut> : IDay where TOut : notnull {
	TIn ParseInput(string input);

	TOut PartOne(TIn input);
	TOut PartTwo(TIn input);

	string IDay.SolvePartOne(string input) => PartOne(ParseInput(input)).ToString()!;
	string IDay.SolvePartTwo(string input) => PartTwo(ParseInput(input)).ToString()!;
}
