using System;
using System.ComponentModel.DataAnnotations;

namespace Example.Models.ViewModel
{
    public class VMStudent
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên không được để trống")]
        public string Name { get; set; }

        public DateTime? Birth { get; set; }

        public string Gender { get; set; }

        public string ImgUrl { get; set; }

        public string Mssv { get; set; }

        public string Description { get; set; }
    }
}