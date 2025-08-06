using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.Comment
{
    public class UpdateCommentDto
    {
        [Required]
        [MinLength(5, ErrorMessage = "Title cant be less then 5 characters")]
        [MaxLength(280, ErrorMessage ="Title cant be over 280 characters")]
        public string Title { get; set; } = string.Empty;
        [Required]
        [MinLength(5, ErrorMessage = "Content cant be less then 5 characters")]
        [MaxLength(280, ErrorMessage ="Content cant be over 280 characters")]
        public string Content { get; set; } = string.Empty; 
    }
}