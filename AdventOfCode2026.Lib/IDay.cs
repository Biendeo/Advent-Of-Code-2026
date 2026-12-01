using System.Diagnostics;

namespace AdventOfCode2026.Lib;

public interface IDay {
	public int Year { get; }
	public int Day { get; }
	public string PartOne(string input);
	public string PartTwo(string input);
	public (string Output, long DurationMs) PartOneTimedFormatted(string input);
	public (string Output, long DurationMs) PartTwoTimedFormatted(string input);
}

public interface IDay<TIn1, TOut1, TIn2, TOut2> : IDay {
	string IDay.PartOne(string input) => FormatPartOneOutput(PartOne(ParsePartOneInput(input)));
	public TIn1 ParsePartOneInput(string input);
	public string FormatPartOneOutput(TOut1 output);
	public TOut1 PartOne(TIn1 input);
	string IDay.PartTwo(string input) => FormatPartTwoOutput(PartTwo(ParsePartTwoInput(input)));
	public TIn2 ParsePartTwoInput(string input);
	public string FormatPartTwoOutput(TOut2 output);
	public TOut2 PartTwo(TIn2 input);

	public (TOut1 Output, long DurationMs) PartOneTimed(TIn1 input) {
		Stopwatch stopwatch = new();
		stopwatch.Start();
		TOut1 result = PartOne(input);
		stopwatch.Stop();
		return (result, stopwatch.ElapsedMilliseconds);
	}

	(string Output, long DurationMs) IDay.PartOneTimedFormatted(string input) {
		Stopwatch stopwatch = new();
		stopwatch.Start();
		string result = PartOne(input);
		stopwatch.Stop();
		return (result, stopwatch.ElapsedMilliseconds);
	}

	public (TOut2 Output, long DurationMs) PartTwoTimed(TIn2 input) {
		Stopwatch stopwatch = new();
		stopwatch.Start();
		TOut2 result = PartTwo(input);
		stopwatch.Stop();
		return (result, stopwatch.ElapsedMilliseconds);
	}

	(string Output, long DurationMs) IDay.PartTwoTimedFormatted(string input) {
		Stopwatch stopwatch = new();
		stopwatch.Start();
		string result = PartTwo(input);
		stopwatch.Stop();
		return (result, stopwatch.ElapsedMilliseconds);
	}
}
