using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using GestionCentreLoisirs.Data;
using GestionCentreLoisirs.Models;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace GestionCentreLoisirs
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            GestionBaseDonnees maBaseDeDonnees = GestionBaseDonnees.GetInstance();
            bool connexionReussie = maBaseDeDonnees.TesterConnexion();
            if (connexionReussie) 
            {
                System.Diagnostics.Debug.WriteLine("Connexion réussie");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("Connextion échouée");
            }
        

        }
    }
}
