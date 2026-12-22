#nullable enable
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GalacticShrine.Configuration;
using GalacticShrine.Apparence.GsC.Configuration;
using GalacticShrine.Apparence.Fenetres;
using GalacticShrine.Apparence.Themes;

namespace {{NamespaceProjet}} {

	public sealed class FormulairePrincipal : FenetreWinForms {

		private readonly Panel _Contenu;
		private readonly Label _Titre;
		private readonly Label _Etat;

		public FormulairePrincipal() {
			SuspendLayout();

			Text = "{{NomProjet}}";
			ImageIconeTitre = CreerIcone();

			string CheminConfiguration = Path.Combine(AppContext.BaseDirectory, "Configuration", "Apparence.GsC");
			OptionsApparence Options = ConfigurationApparence.ChargerOuCreer(CheminConfiguration);
			MoteurApparence.Configurer(Options);

			_Contenu = new Panel {
				BackColor = Color.FromArgb(34, 43, 51),
				TabStop = false
			};

			_Titre = new Label {
				AutoSize = false,
				BackColor = Color.Transparent,
				ForeColor = Color.White,
				Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point),
				Text = "Application générée avec GalacticShrine.Apparence",
				TextAlign = ContentAlignment.MiddleLeft
			};

			_Etat = new Label {
				AutoSize = false,
				BackColor = Color.FromArgb(26, 34, 42),
				ForeColor = Color.White,
				Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point),
				Padding = new Padding(12),
				TextAlign = ContentAlignment.TopLeft
			};

			_Contenu.Controls.Add(_Titre);
			_Contenu.Controls.Add(_Etat);
			Controls.Add(_Contenu);

			MinimumSize = new Size(820, 520);
			Size = new Size(1100, 760);

			RepositionnerContenu();
			ActualiserEtat();

			ResumeLayout(false);
		}

		protected override void OnResize(EventArgs E) {
			base.OnResize(E);
			RepositionnerContenu();
		}

		private void RepositionnerContenu() {
			if(_Contenu is null || _Titre is null || _Etat is null) {
				return;
			}

			int Haut = MoteurApparence.Options.AfficherBarreTitre ? MoteurApparence.ThemeActuel.HauteurBarreTitre + 24 : 28;
			int Marge = 34;

			_Contenu.SetBounds(Marge, Haut, Math.Max(200, ClientSize.Width - (Marge * 2)), Math.Max(180, ClientSize.Height - Haut - Marge));

			int MargeInterne = 24;
			int LargeurInterne = Math.Max(100, _Contenu.ClientSize.Width - (MargeInterne * 2));

			_Titre.SetBounds(MargeInterne, 22, LargeurInterne, 36);
			_Etat.SetBounds(MargeInterne, _Titre.Bottom + 18, LargeurInterne, 150);
		}

		private void ActualiserEtat() {
			RapportThemeApparence Rapport = ValidateurThemeApparence.Analyser(MoteurApparence.ThemeActuel);

			_Etat.Text =
$@"Thème      : {MoteurApparence.Options.NomDuTheme}
Source     : {SourceThemeActuel}
Valide     : {Rapport.EstValide}
Erreurs    : {Rapport.Erreurs.Count}
Avert.     : {Rapport.Avertissements.Count}
Barre      : {MoteurApparence.ThemeActuel.HauteurBarreTitre}px
Bordure    : {MoteurApparence.ThemeActuel.TailleBordure}px";
		}

		private static Image CreerIcone() {
			Bitmap Image = new(18, 18);

			using Graphics Graphique = Graphics.FromImage(Image);
			Graphique.Clear(Color.Transparent);

			using SolidBrush Brosse = new(Color.FromArgb(215, 230, 240));
			Graphique.FillEllipse(Brosse, 1, 1, 16, 16);

			using Pen Stylo = new(Color.FromArgb(45, 55, 65), 2);
			Graphique.DrawEllipse(Stylo, 2, 2, 14, 14);

			return Image;
		}
	}
}
