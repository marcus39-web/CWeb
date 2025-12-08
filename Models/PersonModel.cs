namespace CWeb.Models
{
    public class PersonModel
    {
        public int PersonId { get; set; }
        public string? Lastname { get; set; }
        public string? Firstname { get; set; }
        public string? Gender { get; set; }
        public DateTime Birthday { get; set; }
        public int? AdressId { get; set; }

        public virtual AdressModel? Adress { get; set; }
    }
}
