namespace OverwatchDetailsApp.Pages.CsFiles
{
    public class Contact_Info
    {
        public Contact_Info()
        {

        }

        public Contact_Info(string name, string email)
        {
            Name = name;
            Email = email;
        }

        public string Name { get; set; }
        public string Email { get; set; }
    }
}
