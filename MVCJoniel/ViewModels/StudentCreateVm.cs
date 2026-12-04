using System.ComponentModel.DataAnnotations;

namespace MVCJoniel.ViewModels
{
    public class StudentCreateVm
    {
        [Required, StringLength(80)]
        public string FirstName { get; set; } = "";

        [Required, StringLength(80)]
        public string LastName { get; set; } = "";

        [Required, StringLength(15)]
        public string StudentNumber { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, StringLength(80)]
        public string Course { get; set; } = "";
    }
}

