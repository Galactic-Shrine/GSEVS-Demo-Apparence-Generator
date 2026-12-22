#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace GalacticShrine.Apparence.Generator {

	/**
	 * <summary>
	 *   [FR] Démonstration de génération d'une application WinForms utilisant GalacticShrine.Apparence.
	 *   [EN] Demonstration generator for a WinForms application using GalacticShrine.Apparence.
	 * </summary>
	 **/
	internal static class Program {

		private const string NomTemplate = "WinFormsApparence";
		private const string NomProjetParDefaut = "GalacticShrine.Apparence.GeneratedDemo";
		private const string ThemeParDefaut = "Sombre";

		private static int Main(string[] Arguments) {
			Console.OutputEncoding = Encoding.UTF8;

			try {
				OptionsGeneration Options = OptionsGeneration.Analyser(Arguments);

				if(Options.AfficherAide) {
					AfficherAide();
					return 0;
				}

				Console.WriteLine("GalacticShrine.Apparence.Generator");
				Console.WriteLine();

				string Racine = TrouverRacineDepot();
				string DossierSortie = Options.DossierSortie is not null
					? Path.GetFullPath(Options.DossierSortie)
					: Path.Combine(Racine, "Build", "TemplatesOutput", Options.NomProjet);

				string DossierTemplate = TrouverDossierTemplate(Racine);

				Console.WriteLine($"Racine   : {Racine}");
				Console.WriteLine($"Template : {NomTemplate}");
				Console.WriteLine($"Projet   : {Options.NomProjet}");
				Console.WriteLine($"Thème    : {Options.NomDuTheme}");
				Console.WriteLine($"Sortie   : {DossierSortie}");
				Console.WriteLine($"Force    : {Options.Forcer}");
				Console.WriteLine();

				ResultatGeneration Resultat = Generer(Racine, DossierTemplate, DossierSortie, Options);

				Console.WriteLine("Génération terminée avec succès.");
				Console.WriteLine($"Fichiers transformés : {Resultat.FichiersTransformes}");
				Console.WriteLine($"Fichiers copiés      : {Resultat.FichiersCopies}");
				Console.WriteLine();
				Console.WriteLine("Commande de test :");
				Console.WriteLine($@"dotnet run --framework net10.0-windows --project ""{Path.Combine(DossierSortie, $"{Options.NomProjet}.csproj")}""");

				return 0;
			}
			catch(Exception Exception) {
				Console.Error.WriteLine(Exception.Message);
				Console.Error.WriteLine();
				Console.Error.WriteLine("Utilise --help pour afficher l'aide.");
				return 1;
			}
		}

		private static void AfficherAide() {
			Console.WriteLine("""
GalacticShrine.Apparence.Generator

Utilisation :
  dotnet run --framework net10.0 --project Src\Démonstrations\Apparence.Generator\Apparence.Generator.csproj -- [options]

Options :
  -n, --name <nom>       Nom du projet généré.
                          Défaut : GalacticShrine.Apparence.GeneratedDemo

  -o, --output <dossier> Dossier de sortie.
                          Défaut : Build\TemplatesOutput\<nom>

  -t, --theme <nom>      Thème par défaut écrit dans Config\Apparence.GsC.
                          Défaut : Sombre

  -f, --force            Supprime le dossier de sortie s'il existe déjà.

  -h, --help             Affiche cette aide.

Compatibilité :
  Les anciens arguments positionnels restent acceptés :
    Apparence.Generator <nom> <dossier>

Exemples :
  Lancer-Apparence-Generator.bat

  dotnet run --framework net10.0 --project Src\Démonstrations\Apparence.Generator\Apparence.Generator.csproj -- --name MonApp --theme Lumineux --force

  dotnet run --framework net10.0 --project Src\Démonstrations\Apparence.Generator\Apparence.Generator.csproj -- --name MonApp --output D:\Temp\MonApp --theme Sombre --force
""");
		}

		private static string TrouverRacineDepot() {
			string? Dossier = Environment.CurrentDirectory;

			while(!string.IsNullOrWhiteSpace(Dossier)) {
				if(File.Exists(Path.Combine(Dossier, "Galactic-Shrine.slnx"))) {
					return Dossier;
				}

				Dossier = Directory.GetParent(Dossier)?.FullName;
			}

			throw new DirectoryNotFoundException("Impossible de trouver la racine du dépôt Galactic-Shrine.");
		}

		private static string TrouverDossierTemplate(string Racine) {
			string DepuisSources = Path.Combine(Racine, "Src", "Démonstrations", "Apparence.Generator", "Templates", NomTemplate);

			if(Directory.Exists(DepuisSources)) {
				return DepuisSources;
			}

			string DepuisSortie = Path.Combine(AppContext.BaseDirectory, "Templates", NomTemplate);

			if(Directory.Exists(DepuisSortie)) {
				return DepuisSortie;
			}

			throw new DirectoryNotFoundException($"Template introuvable : {NomTemplate}");
		}

		private static ResultatGeneration Generer(string Racine, string DossierTemplate, string DossierSortie, OptionsGeneration Options) {
			if(Directory.Exists(DossierSortie)) {
				if(!Options.Forcer) {
					throw new InvalidOperationException($"Le dossier de sortie existe déjà : {DossierSortie}. Relance avec --force pour le remplacer.");
				}

				Directory.Delete(DossierSortie, true);
			}

			Directory.CreateDirectory(DossierSortie);

			string CheminProjetApparence = Path.Combine(Racine, "Src", "Dll", "GalacticShrine.Apparence", "GalacticShrine.Apparence.csproj");
			string CheminProjetApparenceWinForms = Path.Combine(Racine, "Src", "Dll", "GalacticShrine.Apparence.WinForms", "GalacticShrine.Apparence.WinForms.csproj");
			string CheminProjetApparenceGsC = Path.Combine(Racine, "Src", "Dll", "GalacticShrine.Configuration.Apparence", "GalacticShrine.Configuration.Apparence.csproj");
			string CheminThemes = Path.Combine(Racine, "Src", "Dll", "GalacticShrine.Apparence.WinForms", "Themes");
			string CheminThemeSombre = Path.Combine(CheminThemes, "Sombre");
			string CheminThemeLumineux = Path.Combine(CheminThemes, "Lumineux");

			Dictionary<string, string> Jetons = new(StringComparer.OrdinalIgnoreCase) {
				["{{NomProjet}}"] = Options.NomProjet,
				["{{NamespaceProjet}}"] = NettoyerNamespace(Options.NomProjet),
				["{{ThemeParDefaut}}"] = Options.NomDuTheme,
				["{{CheminReferenceApparence}}"] = NormaliserCheminProjet(Path.GetRelativePath(DossierSortie, CheminProjetApparence)),
				["{{CheminReferenceApparenceWinForms}}"] = NormaliserCheminProjet(Path.GetRelativePath(DossierSortie, CheminProjetApparenceWinForms)),
				["{{CheminReferenceApparenceGsC}}"] = NormaliserCheminProjet(Path.GetRelativePath(DossierSortie, CheminProjetApparenceGsC)),
				["{{CheminThemesGsP}}"] = NormaliserCheminProjet(Path.Combine(Path.GetRelativePath(DossierSortie, CheminThemes), "*.GsP")),
				["{{CheminThemeSombre}}"] = NormaliserCheminProjet(Path.Combine(Path.GetRelativePath(DossierSortie, CheminThemeSombre), "**", "*")),
				["{{CheminThemeLumineux}}"] = NormaliserCheminProjet(Path.Combine(Path.GetRelativePath(DossierSortie, CheminThemeLumineux), "**", "*"))
			};

			ResultatGeneration Resultat = new();

			foreach(string FichierSource in Directory.EnumerateFiles(DossierTemplate, "*", SearchOption.AllDirectories)) {
				string CheminRelatif = Path.GetRelativePath(DossierTemplate, FichierSource);
				string CheminDestinationRelatif = RemplacerJetons(CheminRelatif, Jetons);

				bool Transformer = CheminDestinationRelatif.EndsWith(".tpl", StringComparison.OrdinalIgnoreCase);

				if(Transformer) {
					CheminDestinationRelatif = CheminDestinationRelatif[..^4];
				}

				string FichierDestination = Path.Combine(DossierSortie, CheminDestinationRelatif);
				Directory.CreateDirectory(Path.GetDirectoryName(FichierDestination)!);

				if(Transformer) {
					string Texte = File.ReadAllText(FichierSource);
					File.WriteAllText(FichierDestination, RemplacerJetons(Texte, Jetons), new UTF8Encoding(true));
					Resultat.FichiersTransformes++;
				}
				else {
					File.Copy(FichierSource, FichierDestination, true);
					Resultat.FichiersCopies++;
				}
			}

			File.WriteAllText(
				Path.Combine(DossierSortie, "Lancer-GeneratedDemo.bat"),
				CreerLanceur(Options.NomProjet),
				Encoding.ASCII
			);

			Resultat.FichiersTransformes++;
			return Resultat;
		}

		private static string NormaliserCheminProjet(string Chemin) {
			return Chemin.Replace(Path.DirectorySeparatorChar, '\\').Replace(Path.AltDirectorySeparatorChar, '\\');
		}

		private static string RemplacerJetons(string Texte, Dictionary<string, string> Jetons) {
			foreach(KeyValuePair<string, string> Jeton in Jetons) {
				Texte = Texte.Replace(Jeton.Key, Jeton.Value, StringComparison.Ordinal);
			}

			return Texte;
		}

		private static string NettoyerNamespace(string NomProjet) {
			StringBuilder Builder = new();

			foreach(char Caractere in NomProjet) {
				if(char.IsLetterOrDigit(Caractere) || Caractere == '.') {
					Builder.Append(Caractere);
				}
			}

			return Builder.Length == 0 ? "GalacticShrine.Apparence.GeneratedDemo" : Builder.ToString();
		}

		private static string CreerLanceur(string NomProjet) {
			return $"""
@echo off
setlocal

cd /d "%~dp0"

dotnet run --framework net10.0-windows --project "{NomProjet}.csproj"

echo.
echo Code de sortie : %ERRORLEVEL%
pause

endlocal
""".Replace("\n", "\r\n");
		}

		private sealed class OptionsGeneration {

			public string NomProjet { get; private set; } = NomProjetParDefaut;

			public string NomDuTheme { get; private set; } = ThemeParDefaut;

			public string? DossierSortie { get; private set; }

			public bool Forcer { get; private set; }

			public bool AfficherAide { get; private set; }

			public static OptionsGeneration Analyser(string[] Arguments) {
				OptionsGeneration Options = new();
				List<string> Positionnels = new();

				for(int Index = 0; Index < Arguments.Length; Index++) {
					string Argument = Arguments[Index];

					switch(Argument) {
						case "-h":
						case "--help":
						case "/?":
							Options.AfficherAide = true;
							break;

						case "-f":
						case "--force":
							Options.Forcer = true;
							break;

						case "-n":
						case "--name":
							Options.NomProjet = LireValeur(Arguments, ref Index, Argument);
							break;

						case "-o":
						case "--output":
							Options.DossierSortie = LireValeur(Arguments, ref Index, Argument);
							break;

						case "-t":
						case "--theme":
							Options.NomDuTheme = LireValeur(Arguments, ref Index, Argument);
							break;

						default:
							if(Argument.StartsWith("-", StringComparison.Ordinal)) {
								throw new ArgumentException($"Option inconnue : {Argument}");
							}

							Positionnels.Add(Argument);
							break;
					}
				}

				if(Positionnels.Count > 0) {
					Options.NomProjet = Positionnels[0];
				}

				if(Positionnels.Count > 1) {
					Options.DossierSortie = Positionnels[1];
				}

				if(Positionnels.Count > 2) {
					throw new ArgumentException("Trop d'arguments positionnels. Utilise --help pour afficher l'aide.");
				}

				Options.NomProjet = NormaliserNomProjet(Options.NomProjet);
				Options.NomDuTheme = NormaliserTheme(Options.NomDuTheme);

				return Options;
			}

			private static string LireValeur(string[] Arguments, ref int Index, string Option) {
				if(Index + 1 >= Arguments.Length) {
					throw new ArgumentException($"L'option {Option} attend une valeur.");
				}

				Index++;
				string Valeur = Arguments[Index];

				if(string.IsNullOrWhiteSpace(Valeur)) {
					throw new ArgumentException($"L'option {Option} ne peut pas être vide.");
				}

				return Valeur.Trim();
			}

			private static string NormaliserNomProjet(string NomProjet) {
				string Valeur = string.IsNullOrWhiteSpace(NomProjet) ? NomProjetParDefaut : NomProjet.Trim();

				foreach(char Caractere in Path.GetInvalidFileNameChars()) {
					Valeur = Valeur.Replace(Caractere, '.');
				}

				return string.IsNullOrWhiteSpace(Valeur) ? NomProjetParDefaut : Valeur;
			}

			private static string NormaliserTheme(string NomDuTheme) {
				return string.IsNullOrWhiteSpace(NomDuTheme) ? ThemeParDefaut : NomDuTheme.Trim();
			}
		}

		private sealed class ResultatGeneration {

			public int FichiersTransformes { get; set; }

			public int FichiersCopies { get; set; }
		}
	}
}
