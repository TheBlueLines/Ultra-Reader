namespace Ultra_Reader
{
	internal static class Program
	{
		[STAThread]
		private static void Main(string[] args)
		{
			if (args.Length >= 2)
			{
				ApplicationConfiguration.Initialize();
				Application.SetColorMode(SystemColorMode.System);
				Application.Run(new Form1(args[0], args[1]));
				return;
			}
			Console.WriteLine("Usage: Ultra Reader <token> <guild id>");
		}
	}
}