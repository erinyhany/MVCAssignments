namespace MVCSession2.ViewModel.Trainer
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Speciality { get; set; } = default!;
        public string? Address { get; internal set; }
        public string? Gender { get; internal set; }
        public DateOnly? DateOfBirth { get; internal set; }
        public DateTime HireDate { get; internal set; }
    }
}
