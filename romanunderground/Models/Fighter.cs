using Microsoft.AspNetCore.Http;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace romanunderground.Models
{
    public class Fighter
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        // 👇 TAMBAHKAN TANDA TANYA (?) DISINI
        public string? Id { get; set; }

        // --- DATA AKUN ---
        [Required(ErrorMessage = "Username wajib diisi")]
        [Display(Name = "Username")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password wajib diisi")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        // --- BIODATA ---
        [Required(ErrorMessage = "Nama Lengkap wajib diisi")]
        [Display(Name = "Nama Lengkap")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Gaya Bela Diri")]
        public string MartialArt { get; set; }

        [Display(Name = "Berat Badan (kg)")]
        public double Weight { get; set; }

        [Display(Name = "Tinggi Badan (cm)")]
        public double Height { get; set; }

        [Display(Name = "Tingkat Keahlian")]
        public string SkillLevel { get; set; }

        [Display(Name = "Lokasi")]
        public string Location { get; set; }

        // --- BAGIAN FOTO ---

        [Display(Name = "Foto Profil")]
        // 👇 TAMBAHKAN TANDA TANYA (?) DISINI
        public string? ProfileImage { get; set; }

        [BsonIgnore]
        [Display(Name = "Upload Foto")]
        // 👇 TAMBAHKAN TANDA TANYA (?) DISINI
        public IFormFile? ImageFile { get; set; }
    }
}