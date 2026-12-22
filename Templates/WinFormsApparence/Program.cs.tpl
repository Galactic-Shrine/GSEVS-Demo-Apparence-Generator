#nullable enable
using System;
using System.Windows.Forms;

namespace {{NamespaceProjet}} {

	internal static class Program {

		[STAThread]
		private static int Main() {
			Console.WriteLine("{{NomProjet}}");

			try {
				ApplicationConfiguration.Initialize();
				Application.Run(new FormulairePrincipal());
				return 0;
			}
			catch(Exception Exception) {
				MessageBox.Show(Exception.ToString(), "{{NomProjet}}", MessageBoxButtons.OK, MessageBoxIcon.Error);
				Console.Error.WriteLine(Exception);
				return 1;
			}
		}
	}
}
