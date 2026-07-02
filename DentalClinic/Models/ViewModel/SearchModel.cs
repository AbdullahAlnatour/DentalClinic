namespace DentalClinic.Models.ViewModel
{
    public class SearchModel
    {
       public int PatientId { get; set; }
        public string PatientName { get; set; }
       
        public eTreatmentStatus Status { get; set; }

        public DateTime AppointmentDate { get; set; }
        
        public IEnumerable<Admin> results { get;set;} = new List<Admin>();

    }
}
