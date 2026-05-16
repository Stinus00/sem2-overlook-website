namespace SharedLibrary.Interface
{
    public class Groups
    {
        int ID;
        string name;
        public Groups(int ID, string name) 
        {
            this.ID = ID;
            this.name = name;
        }

        public string[] GetInfo()
        {
            return [ID.ToString(), name];
        }
    }
}