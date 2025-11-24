using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace romanunderground.Models
{
    public class SparringRequest
    {
        // ID Unik untuk setiap surat tantangan (Dibuat otomatis oleh MongoDB)
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // --- SIAPA PENGIRIMNYA? (SENDER) ---
        [Required]
        public string SenderId { get; set; }

        public string? SenderName { get; set; } // Kita simpan namanya juga biar mudah ditampilkan

        // --- SIAPA TARGETNYA? (TARGET) ---
        [Required]
        public string TargetId { get; set; }

        public string? TargetName { get; set; }

        // --- DETAIL TANTANGAN ---

        [Required(ErrorMessage = "Tanggal wajib diisi")]
        [DataType(DataType.Date)]
        [Display(Name = "Tanggal Sparing")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Jam wajib diisi")]
        [DataType(DataType.Time)]
        [Display(Name = "Jam Mulai")]
        public DateTime Time { get; set; }

        [Required(ErrorMessage = "Lokasi wajib diisi")]
        [Display(Name = "Lokasi Usulan")]
        public string Location { get; set; }

        [Display(Name = "Pesan Tambahan")]
        public string? Message { get; set; }

        // Status: "Pending" (Menunggu), "Accepted" (Diterima), "Rejected" (Ditolak)
        public string Status { get; set; } = "Pending";

        // Kapan request ini dibuat?
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}