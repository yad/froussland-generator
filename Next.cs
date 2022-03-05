namespace epub2json
{
    class Next
    {
        public Next(string identifier)
        {
            this.Identifier = identifier;
        }

        public Next(int identifier) :
            this(identifier.ToString())
        {
        }

        public string Identifier { get; private set; }
        public string Condition { get; set; }
    }
}
