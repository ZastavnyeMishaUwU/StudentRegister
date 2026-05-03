using System;
using System.ComponentModel.DataAnnotations;

namespace StudentRegister.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введіть ім'я студента")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ім'я має бути від 2 до 50 символів")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть прізвище студента")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Прізвище має бути від 2 до 50 символів")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть вік студента")]
        [Range(16, 100, ErrorMessage = "Вік має бути від 16 до 100")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Введіть групу студента")]
        [StringLength(20, ErrorMessage = "Назва групи занадто довга")]
        public string Group { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть email студента")]
        [EmailAddress(ErrorMessage = "Некоректний email")]
        public string Email { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}