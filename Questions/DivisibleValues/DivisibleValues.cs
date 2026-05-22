namespace Interview;

public static class DivisibleValues
{
	public static void PrintValues(int value1, int value2)
	{
		var valuesAsString = "";
		var lowValue = Math.Min(value1, value2);
		var highValue = Math.Max(value1, value2);

		for(int i = 2; i <= highValue; i+=2)
		{
			if(i % lowValue == 0)
				valuesAsString += i.ToString() + ',';
		}

		Console.WriteLine(valuesAsString.TrimEnd(','));
	}
}