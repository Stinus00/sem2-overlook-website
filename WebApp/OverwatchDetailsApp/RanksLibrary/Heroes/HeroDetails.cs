using System.Text.Json.Serialization;

namespace RanksLibrary.Heroes
{

    // Put in different Library and make all classes different files !!!

    public class HeroDetails
    {

        public string? name { get; set; }
        public string? description { get; set; }
        public string? portrait { get; set; }
        public string? role { get; set; }
        public string? location { get; set; }
        public Hitpoints? hitpoints { get; set; }
        public List<Ability>? abilities { get; set; }
        public Story? story { get; set; }

        private string? key;
        public string? DateChanged { get; set; }

        public string Key
        {
            get { return key!; }
        }

        public HeroDetails()
        {

        }

        public HeroDetails (
            string? key,
            string? name,
            string? description,
            string? portrait,
            string? role,
            string? location,
            string? dateChanged
            )
        {
            this.key = key!;
            this.name = name!;
            this.description = description!;
            this.portrait = portrait!;
            this.role = role!;
            this.location = location!;
            this.DateChanged = dateChanged!;
        }

        [JsonConstructor]
        public HeroDetails(
            string? name,
            string? description,
            string? portrait,
            string? role,
            string? location,
            Hitpoints hitpoints,
            List<Ability> abilities,
            Story story
            )
        {
            this.name = name!;
            this.description = description!;
            this.portrait = portrait!;
            this.role = role!;
            this.location = location!;
            this.hitpoints = hitpoints;
            this.abilities = abilities;
            this.story = story;
        }

        public string[] GetInfo()
        {
            string[] heroArray =
            [
                key!,
                DateChanged!,
                role!,
                description!,
            ];
            return heroArray;
        }
    }
}
