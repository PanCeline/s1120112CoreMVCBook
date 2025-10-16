using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _411201126CoreMVC.Models
{
    public class Spot
    {
        [Key]
        public int BookId { get; set; }                 // 主鍵

        [Required, StringLength(150)]
        public string Title { get; set; }               // 書名（必填、最長150）

        [StringLength(100)]
        public string? Author { get; set; }             // 作者（可空、最長100）


        public DateTime CreatedAt { get; set; } = DateTime.Now;
    // 推薦該景點的學生 (外鍵)
    [ForeignKey("Recommender")]
    public int RecommenderId { get; set; }
    public Student? Recommender { get; set; }
    // 一個景點可以被多張投票記錄關聯 (? : 允許為 null, FK: 不會輸入資料)
    // public ICollection<Vote>? Votes { get; set; }
    }
}