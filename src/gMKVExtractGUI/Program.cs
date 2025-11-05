using gMKVToolNix.Forms;
using System.Reflection;

namespace gMKVExtractGUI
{
	static class Program
	{
		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main(string[] args)
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);

			if (!File.Exists(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "gMKVToolNix.dll")))
			{
				MessageBox.Show(
					"The gMKVToolNix.dll was not found! Please download and reinstall gMKVExtractGUI!",
					"An error has occured!",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);

				Environment.Exit(1);
			}

			if (!File.Exists(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "Newtonsoft.Json.dll")))
			{
				MessageBox.Show(
					"The Newtonsoft.Json.dll was not found! Please download and reinstall gMKVExtractGUI!",
					"An error has occured!",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);

				Environment.Exit(1);
			}

			Application.Run(new frmMain2(Assembly.GetExecutingAssembly()));
		}
	}
}
