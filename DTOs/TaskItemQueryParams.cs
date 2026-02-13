using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace ASP.NET_16_TaskFlow_with_ownership.DTOs
{
    public class TaskItemQueryParams
    {
        [Required]
        [Range(5, 15)]
        public int Page { get; set; }
        public int Size { get; set; }
        public string? Sort { get; set; }
        public string? SortDirection { get; set; } = "asc";

        //[Required]
        //[EmailAddress]
        //[MinLength(5)]
        //[StatusValidation]
        public string? Status { get; set; } 
        public string? Priority { get; set; } 
        public string? Search { get; set; }

        public int? ProjectId { get; set; }


        public void Validate () 
        {
            if (Page < 1) Page = 1;
            if (Size < 1) Page = 10;
            if (Size > 100) Page = 100;
            if (string.IsNullOrWhiteSpace(SortDirection)) SortDirection = "asc";
            SortDirection = SortDirection.ToLower();
            if(SortDirection != "asc" && SortDirection != "desc") SortDirection = "asc";
        }
    }
}

//public class StatusValidation: ValidationAttribute 
//{
//    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
//    {
//        if (value is not string status)
//        {
//            return new ValidationResult("Status must be a string");
//        }
//        if(status != "ToDo" && status != "InProgress" && status != "Done")
//        {
//            return new ValidationResult("Status must be a ToDo or InProgress or Done");
//        }
//        return ValidationResult.Success;
//    }
//}