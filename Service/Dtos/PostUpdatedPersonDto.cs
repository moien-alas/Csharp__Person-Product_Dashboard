

namespace Service.Dtos
{
    public class PostUpdatedPersonDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Fullname => $"{FirstName},{LastName}";
    }
}


