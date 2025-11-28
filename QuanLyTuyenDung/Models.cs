using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace WpfTuyenDung
{
    // Model Ứng viên
    public class UngVien
    {
        public int Id { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string ViTri { get; set; }
        public string TrangThai { get; set; } = "Mới"; // Mặc định

        // Property hiển thị trên ComboBox (VD: "1 - Nguyen Van A")
        public string DisplayInfo => $"{Id} - {HoTen}";
    }

    // Model Lịch Phỏng Vấn
    public class LichPhongVan
    {
        public int Id { get; set; }
        public int UngVienId { get; set; }
        public string TenUngVien { get; set; } // Lưu thêm tên để dễ hiển thị trên Grid
        public DateTime ThoiGian { get; set; }
        public string NguoiPhongVan { get; set; }
        public string GhiChu { get; set; }
    }

    // Database chung
    public class Database
    {
        public List<UngVien> UngViens { get; set; } = new List<UngVien>();
        public List<LichPhongVan> LichPVs { get; set; } = new List<LichPhongVan>();
    }

    // Xử lý đọc ghi file
    public class DataService
    {
        private readonly string _path = "data.json";

        public void Save(Database db)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };
            File.WriteAllText(_path, JsonSerializer.Serialize(db, options));
        }

        public Database Load()
        {
            if (!File.Exists(_path)) return new Database();
            var json = File.ReadAllText(_path);
            if (string.IsNullOrWhiteSpace(json)) return new Database();
            return JsonSerializer.Deserialize<Database>(json);
        }
    }
}
namespace QuanLyTuyenDung
{
    // Model Ứng viên
    public class UngVien
    {
        public int Id { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string ViTri { get; set; }
        public string LinkCV { get; set; }
        public string TrangThai { get; set; } = "Mới"; // Mặc định

        // Property hiển thị trên ComboBox (VD: "1 - Nguyen Van A")
        public string DisplayInfo => $"{Id} - {HoTen}";
    }

    // Model Hồ Sơ Ứng Tuyển
    public class HoSoUngTuyen
    {
        public int Id { get; set; }
        public int UngVienId { get; set; }
        public string TenUngVien { get; set; }
        public string ViTriUngTuyen { get; set; }
        public DateTime NgayNopHS { get; set; }
        public string LinkCV { get; set; } // Đường dẫn file CV
        public string TrangThai { get; set; } = "Chờ duyệt"; // Chờ duyệt, Đã duyệt, Từ chối
        public string GhiChu { get; set; }

        public string DisplayInfo => $"{TenUngVien} - {ViTriUngTuyen}";
    }

    // Model Lịch Phỏng Vấn
    public class LichPhongVan
    {
        public int Id { get; set; }
        public int UngVienId { get; set; }
        public string TenUngVien { get; set; } // Lưu thêm tên để dễ hiển thị trên Grid
        public DateTime ThoiGian { get; set; }
        public string NguoiPhongVan { get; set; }
        public string GhiChu { get; set; }
    }

    // Database chung
    public class Database
    {
        public List<UngVien> UngViens { get; set; } = new List<UngVien>();
        public List<HoSoUngTuyen> HoSoUngTuyens { get; set; } = new List<HoSoUngTuyen>();
        public List<LichPhongVan> LichPVs { get; set; } = new List<LichPhongVan>();
    }

    // Xử lý đọc ghi file
    public class DataService
    {
        private readonly string _path = "data.json";

        public void Save(Database db)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };
            File.WriteAllText(_path, JsonSerializer.Serialize(db, options));
        }

        public Database Load()
        {
            if (!File.Exists(_path)) return new Database();
            var json = File.ReadAllText(_path);
            if (string.IsNullOrWhiteSpace(json)) return new Database();
            return JsonSerializer.Deserialize<Database>(json);
        }
    }
}