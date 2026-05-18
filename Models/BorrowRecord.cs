using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    public class BorrowRecord
    {
        [Key]
        public int Id { get; set; }
        
        public int BookId { get; set; }
        
        [ForeignKey("BookId")]
        public virtual Book? Book { get; set; }
        
        public int ReaderId { get; set; }
        
        [ForeignKey("ReaderId")]
        public virtual Reader? Reader { get; set; }
        
        public DateTime BorrowDate { get; set; }
        
        public DateTime? ReturnDate { get; set; }
        
        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;
        
        public bool IsReturned => ReturnDate.HasValue;
    }
}