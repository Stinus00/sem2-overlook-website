

using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Text;

namespace OverwatchAdminApp
{
    public partial class newForm : Form
    {
        public newForm()
        {
            InitializeComponent();
        }

        string[]? randoNames;

        public string[] GenerateUsers()
        {
            Random rnd = new Random();
            string[] firstNameSelect = new string[16] { "Ghost", "Space", "Jungle", "Smol", "Gray", "Orange", "Spirit", "Tiny", "Moon", "Water", "Fire", "Earth", "Air", "Carbon", "Huge", "Giant" };
            string[] secondNameSelect = new string[16] { "Pants", "Shirt", "Paws", "Legs", "Arms", "Head", "Monkey", "Gorilla", "Dog", "Cat", "Fish", "Player", "Fruit", "Vegetable", "Rat", "Robot" };
            string[] list = new string[100];
            for (int i = 0; i < 100; i++)
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append(firstNameSelect[rnd.Next(0, 15)]);
                stringBuilder.Append(secondNameSelect[rnd.Next(0, 15)]);
                //stringBuilder.Append(i);
                list[i] = stringBuilder.ToString();
            }
            return list;
        }

        private void btnRando_Click(object sender, EventArgs e)
        {
            randoNames = GenerateUsers();
            listBox1.Items.Clear();
            foreach (string str in randoNames)
            {
                listBox1.Items.Add(str);
            }
            listBox1.Sorted = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            List<StringBuild> list = new List<StringBuild>();
            foreach (var name in randoNames.GroupBy(x => x))
            {
                StringBuild stringBuild = new StringBuild(name.Key, name.Count());
                list.Add(stringBuild);
            }
            List<StringBuild> sortedNames = list.OrderByDescending(n => n.count).ToList();
            foreach (StringBuild str in sortedNames)
            {
                listBox2.Items.Add(str.key + " counts " + str.count + " times ");
            }
        }
    }

    public class StringBuild
    {
        public string key;
        public int count;

        public StringBuild(string key, int count)
        {
            this.key = key;
            this.count = count;
        }
    }
}
