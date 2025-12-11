namespace CWeb.Models.ViewModels
{
    public class PersonCreateViewModel
    {
        public PersonCreateViewModel()
        {
            Person = new Person();
            Adress = new Adress();
            Appointment = new Appointment
            {
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddHours(1)
            };
            Fedstates = new List<Fedstate>();
            People = new List<Person>();
        }

        public Person Person { get; set; }
        public Adress Adress { get; set; }
        public Appointment Appointment { get; set; }
        public List<Fedstate> Fedstates { get; set; }
        public List<Person> People { get; set; }
    }



}