using DatabaseInsertLibrary.Heroes;
using ManagersLibrary;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RanksLibrary.Heroes;
using SharedLibrary.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OverwatchAdminApp
{
    public partial class LoadingBar : Form
    {
        List<Hero> heroes;
        HeroManager heroManager;
        public LoadingBar(List<Hero> heroList, HeroManager heroManager)
        {
            InitializeComponent();
            pbHeroes.Maximum = heroList.Count;
            pbHeroes.Step = 1;
            this.heroes = heroList;

            this.heroManager = heroManager;
        }

        public void StartAdding(List<Hero> heroList)
        {
            try
            {
                using (var w = new WebClient()) //Convert WebClient to HttpClient
                {
                    string loadingString = "Clearing Database";
                    lblLoadingName.Text = loadingString;
                    lblLoadingName.Refresh();

                    heroManager.DeleteHero();

                    int i = 0;

                    foreach (Hero hero1 in heroList)
                    {
                        Thread.Sleep(20);
                        string heroJsonString = "https://overfast-api.tekrop.fr/heroes/" + hero1.key + "?locale=en-us";
                        string json2 = w.DownloadString(heroJsonString);
                        HeroDetails hero = JsonConvert.DeserializeObject<HeroDetails>(json2)!;

                        loadingString = "Loading: ";
                        loadingString += hero1.name;
                        lblLoadingName.Text = loadingString;
                        lblLoadingName.Refresh();

                        heroManager.InsertHero(hero1.key, hero);
                        i++;
                        string loadedString = $"Loaded: {i}/{heroList.Count}";
                        lblLoaded.Text = loadedString;
                        lblLoaded.Refresh();

                        pbHeroes.PerformStep();
                        pbHeroes.Refresh();
                    }
                }
                DialogResult result = MessageBox.Show("Done!", "Loading Done", MessageBoxButtons.OK);
                if (result == DialogResult.OK)
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadingBar_Load(object sender, EventArgs e)
        {

        }

        private void LoadingBar_Shown(object sender, EventArgs e)
        {
            StartAdding(heroes);
        }
    }
}
