using System.ComponentModel.DataAnnotations;

namespace BlazorDemoWithApi.ApiData.Modal
{
    public class MdlUser
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "FullName is required")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Phone is required")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Department is required")]
        public string Department { get; set; }
        public DateTime HireDate { get; set; } = DateTime.Today;
    }
}
