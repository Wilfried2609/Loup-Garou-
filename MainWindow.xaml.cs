using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace LoupGarouApp
{
    public enum RoleType
    {
        Villageois,
        Loup,
        Voyante,
        Salvateur,
        Cupidon,
        Sorciere
    }

    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public class Joueur : INotifyPropertyChanged
        {
            public string Nom { get; set; } = "";

            public RoleType Role { get; set; }

            private bool _estVivant = true;
            public bool EstVivant
            {
                get => _estVivant;
                set { _estVivant = value; OnPropertyChanged(nameof(EstVivant)); OnPropertyChanged(nameof(CardOpacity)); }
            }

            public bool EstFocus { get; set; }
            public bool EstProtege { get; set; }
            public bool EstCibleLoups { get; set; }

            public bool RevealRole { get; set; }

            public double CardOpacity => EstVivant ? 1.0 : 0.3;

            public string RoleDisplay =>
                RevealRole
                ? Role switch
                {
                    RoleType.Loup => "LOUP 🐺",
                    RoleType.Voyante => "VOYANTE 🔮",
                    RoleType.Salvateur => "SALVATEUR 🛡️",
                    RoleType.Cupidon => "CUPIDON 💘",
                    RoleType.Sorciere => "SORCIÈRE 🧪",
                    _ => "VILLAGEOIS 👨‍🌾"
                }
                : "???";

            public SolidColorBrush FocusBrush =>
                EstFocus ? new SolidColorBrush(Color.FromRgb(150, 0, 0))
                         : new SolidColorBrush(Color.FromRgb(30, 30, 35));

            public event PropertyChangedEventHandler? PropertyChanged;
            protected void OnPropertyChanged(string n) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
        }

        public ObservableCollection<Joueur> Village { get; set; } = new();

        private Joueur? selected;

        private int tourNuit = -1;

        private List<RoleType> ordreNuit = new()
        {
            RoleType.Cupidon,
            RoleType.Salvateur,
            RoleType.Voyante,
            RoleType.Loup,
            RoleType.Sorciere
        };

        public RoleType RoleActuel { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void Ajouter_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(InNom.Text))
            {
                Village.Add(new Joueur { Nom = InNom.Text.Trim(), Role = RoleType.Villageois });
                InNom.Clear();
            }
        }

        private void Distribuer_Click(object sender, RoutedEventArgs e)
        {
            var roles = new List<RoleType>();

            if (CheckLoup.IsChecked == true) { roles.Add(RoleType.Loup); roles.Add(RoleType.Loup); }
            if (CheckVoyante.IsChecked == true) roles.Add(RoleType.Voyante);
            if (CheckSalvateur.IsChecked == true) roles.Add(RoleType.Salvateur);
            if (CheckCupidon.IsChecked == true) roles.Add(RoleType.Cupidon);
            if (CheckSorciere.IsChecked == true) roles.Add(RoleType.Sorciere);

            while (roles.Count < Village.Count)
                roles.Add(RoleType.Villageois);

            var rng = new Random();
            var melange = roles.OrderBy(x => rng.Next()).ToList();

            for (int i = 0; i < Village.Count; i++)
                Village[i].Role = melange[i];

            Log("🎭 Rôles distribués");
        }

        private void Suivant_Click(object sender, RoutedEventArgs e)
        {
            tourNuit = (tourNuit + 1) % ordreNuit.Count;
            RoleActuel = ordreNuit[tourNuit];

            TxtGuide.Text = RoleActuel.ToString().ToUpper();

            foreach (var j in Village)
                j.EstFocus = j.EstVivant && j.Role == RoleActuel;

            RefreshUI();
            Log("🌙 Tour de : " + RoleActuel);
        }

        private void Skip_Click(object sender, RoutedEventArgs e)
        {
            Log("⏭ Phase ignorée : " + RoleActuel);
        }

        private void Action_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement btn && btn.DataContext is Joueur cible)
            {
                string action = btn.Tag?.ToString() ?? "";

                if (RoleActuel == RoleType.Salvateur && action == "PROT")
                {
                    cible.EstProtege = true;
                    Log("🛡️ Protège : " + cible.Nom);
                }

                if (RoleActuel == RoleType.Loup && action == "MORT")
                {
                    cible.EstCibleLoups = true;
                    Log("🐺 Ciblé : " + cible.Nom);
                }
            }
        }

        private void Matin_Click(object sender, RoutedEventArgs e)
        {
            string morts = "";

            foreach (var j in Village)
            {
                if (j.EstCibleLoups && !j.EstProtege)
                {
                    j.EstVivant = false;
                    morts += j.Nom + " ";
                }

                j.EstProtege = false;
                j.EstCibleLoups = false;
                j.EstFocus = false;
            }

            tourNuit = -1;
            TxtGuide.Text = "JOUR";

            Log(morts == "" ? "🌙 Nuit calme" : "💀 Morts : " + morts);

            RefreshUI();
        }

        private void SelectJoueur(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement fe && fe.DataContext is Joueur j)
            {
                selected = j;
                Log("🎯 Sélection : " + j.Nom);
            }
        }

        private void ForceKill_Click(object sender, RoutedEventArgs e)
        {
            if (selected != null)
            {
                selected.EstVivant = false;
                Log("⚡ Mort forcée : " + selected.Nom);
                RefreshUI();
            }
        }

        private void RefreshUI()
        {
            foreach (var j in Village)
            {
                j.RevealRole = MjMode.IsChecked == true;
                j.EstFocus = j.EstFocus;
            }
        }

        private void Log(string msg)
        {
            TxtLog.Text = $"[{DateTime.Now:HH:mm}] {msg}\n" + TxtLog.Text;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string n) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

    public class RoleToProtectVisibility : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => (RoleType)value == RoleType.Salvateur ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => null!;
    }

    public class RoleToKillVisibility : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => (RoleType)value == RoleType.Loup ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => null!;
    }
}