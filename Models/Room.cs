using System.ComponentModel.DataAnnotations;


namespace hotel22.Models
{
    public class Room
    {
        [Key]
        public int RoomId { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required]
        public string RoomType { get; set; }
        [Required]
        public decimal PricePerNight { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string ImagePath { get; set; }
    }
}