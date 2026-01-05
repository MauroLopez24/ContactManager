class Contacto
    {
        public int Id {  get; set; }
        public String Nombre {  get; set; }
        public String Telefono { get; set; }

        public Contacto(int id, String nombre, String telefono)
        {
            Id = id;
            Nombre = nombre;
            Telefono = telefono;
        }
    }
