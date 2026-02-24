namespace gestion_utilisateur.models
{
    public class User
    {
        private long _id { get; set; }
        private string _firstName { get; set; }
        private string _lastName { get; set; }
        private string _email { get; set; }

        //Constructeur d'un User
        public User(long id, string firstname, string lastname, string email)
        {
            _id = id;
            _firstName = firstname;
            _lastName = lastname;
            _email = email;
        }

        public long Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Firstname
        {
            get { return _firstName; }
            set { _firstName = value; }
        }

        public string Lastname
        {
            get { return _lastName; }
            set { _lastName = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public override string ToString()
        {
            return $"Utilisateur : \nNom : {_firstName}\nPrenom : {_lastName}\nEmail : {_email}";
        }

    }
}
