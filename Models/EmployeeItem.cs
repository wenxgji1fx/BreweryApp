namespace BreweryApp.Models
{
    public class EmployeeItem
    {
        public int КодСотрудника { get; set; }
        public string ФИО { get; set; }
        public string Должность { get; set; }

        public string Display
        {
            get
            {
                return $"{ФИО} ({Должность})";
            }
        }
    }
}