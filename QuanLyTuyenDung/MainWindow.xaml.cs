using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QuanLyTuyenDung
{
    public partial class MainWindow : Window
    {
        private Database _db;
        private DataService _service;

        public MainWindow()
        {
            InitializeComponent();
            _service = new DataService();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        // Hàm tải dữ liệu lên giao diện
        private void LoadData()
        {
            _db = _service.Load();

            // Đổ dữ liệu vào Grid Ứng viên
            gridUngVien.ItemsSource = null; // Reset
            gridUngVien.ItemsSource = _db.UngViens;

            // Đổ dữ liệu vào ComboBox chọn ứng viên (Tab Lịch PV) - chỉ hiện ứng viên "Chờ xét duyệt"
            cboChonUV.ItemsSource = null;
            cboChonUV.ItemsSource = _db.UngViens.Where(x => x.TrangThai == "Chờ xét duyệt").ToList();

            // Đổ dữ liệu vào ComboBox tiếp nhận hồ sơ - lấy từ HoSoUngTuyens có trạng thái "Chờ tiếp nhận"
            cboUVTiepNhan.ItemsSource = null;
            var hoSoChoTiepNhan = _db.HoSoUngTuyens.Where(x => x.TrangThai == "Chờ tiếp nhận").ToList();

            // Tạo danh sách ứng viên ảo để hiển thị trong ComboBox
            var uvTiepNhan = hoSoChoTiepNhan.Select(hs => new UngVien
            {
                Id = hs.UngVienId,
                HoTen = hs.TenUngVien,
                ViTri = hs.ViTriUngTuyen
            }).ToList();

            cboUVTiepNhan.ItemsSource = uvTiepNhan;

            // Đổ dữ liệu vào Grid Lịch PV
            gridLichPV.ItemsSource = null;
            gridLichPV.ItemsSource = _db.LichPVs;

            // Đổ dữ liệu hồ sơ
            LoadHoSoData();
        }

        // Hàm tải dữ liệu hồ sơ
        private void LoadHoSoData()
        {
            // Grid tiếp nhận hồ sơ - chỉ hiển thị hồ sơ "Chờ tiếp nhận" (đã có lịch PV)
            gridHoSoMoi.ItemsSource = null;
            gridHoSoMoi.ItemsSource = _db.HoSoUngTuyens.Where(x => x.TrangThai == "Chờ tiếp nhận").ToList();

            // Grid duyệt hồ sơ - chỉ hiển thị hồ sơ "Chờ duyệt" (đã được tiếp nhận)
            gridDuyetHS.ItemsSource = null;
            gridDuyetHS.ItemsSource = _db.HoSoUngTuyens.Where(x => x.TrangThai == "Chờ duyệt").ToList();

            // Grid danh sách hồ sơ - hiển thị tất cả
            ApplyHoSoFilter();
        }

        // Áp dụng bộ lọc cho danh sách hồ sơ
        private void ApplyHoSoFilter()
        {
            var selectedFilter = (cboLocTrangThai.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (selectedFilter == "Tất cả")
            {
                gridDanhSachHS.ItemsSource = _db.HoSoUngTuyens;
            }
            else
            {
                gridDanhSachHS.ItemsSource = _db.HoSoUngTuyens.Where(x => x.TrangThai == selectedFilter).ToList();
            }
        }

        // 1. Thêm ứng viên mới
        private void BtnAddUV_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text)) return;

            var viTri = (cboViTri.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (string.IsNullOrEmpty(viTri))
            {
                MessageBox.Show("Vui lòng chọn vị trí!");
                return;
            }

            var newUV = new UngVien
            {
                Id = _db.UngViens.Any() ? _db.UngViens.Max(x => x.Id) + 1 : 1,
                HoTen = txtTen.Text,
                Email = txtEmail.Text,
                ViTri = viTri,
                LinkCV = txtLinkCVUngVien.Text,
                TrangThai = "Chờ xét duyệt"
            };

            _db.UngViens.Add(newUV);
            _service.Save(_db);
            LoadData();

            // Xóa trắng ô nhập
            txtTen.Clear();
            txtEmail.Clear();
            cboViTri.SelectedIndex = -1;
            txtLinkCVUngVien.Clear();
            MessageBox.Show("Đã thêm ứng viên!");
        }

        // 2. Tạo lịch phỏng vấn
        private void BtnTaoLich_Click(object sender, RoutedEventArgs e)
        {
            if (cboChonUV.SelectedValue == null || dpNgayPV.SelectedDate == null)
            {
                MessageBox.Show("Vui lòng chọn Ứng viên và Ngày PV");
                return;
            }

            int uvId = (int)cboChonUV.SelectedValue;
            var uv = _db.UngViens.FirstOrDefault(x => x.Id == uvId);

            // Tạo lịch phỏng vấn
            var lich = new LichPhongVan
            {
                Id = _db.LichPVs.Any() ? _db.LichPVs.Max(x => x.Id) + 1 : 1,
                UngVienId = uvId,
                TenUngVien = uv.HoTen,
                ThoiGian = dpNgayPV.SelectedDate.Value,
                NguoiPhongVan = txtNguoiPV.Text,
                GhiChu = "Phỏng vấn vòng 1"
            };

            _db.LichPVs.Add(lich);

            // Tạo hồ sơ ứng tuyển tự động - Ngày nộp HS = Ngày PV
            var hoSo = new HoSoUngTuyen
            {
                Id = _db.HoSoUngTuyens.Any() ? _db.HoSoUngTuyens.Max(x => x.Id) + 1 : 1,
                UngVienId = uvId,
                TenUngVien = uv.HoTen,
                ViTriUngTuyen = uv.ViTri,
                NgayNopHS = dpNgayPV.SelectedDate.Value, // Ngày nộp = Ngày PV
                LinkCV = uv.LinkCV, // Lấy link CV từ ứng viên
                TrangThai = "Chờ tiếp nhận",
                GhiChu = ""
            };

            _db.HoSoUngTuyens.Add(hoSo);

            // Xóa ứng viên khỏi danh sách (không hiển thị nữa)
            _db.UngViens.Remove(uv);

            _service.Save(_db);
            LoadData();

            // Clear form
            cboChonUV.SelectedIndex = -1;
            dpNgayPV.SelectedDate = null;
            txtNguoiPV.Clear();

            MessageBox.Show("Đã lên lịch thành công!");
        }

        // === Xử lý Tiếp nhận hồ sơ ===

        // Khi chọn ứng viên trong ComboBox, tự động điền thông tin
        private void CboUVTiepNhan_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (cboUVTiepNhan.SelectedValue == null) return;

            int uvId = (int)cboUVTiepNhan.SelectedValue;
            var hoSo = _db.HoSoUngTuyens.FirstOrDefault(x => x.UngVienId == uvId && x.TrangThai == "Chờ tiếp nhận");

            if (hoSo != null)
            {
                // Tự động điền thông tin từ hồ sơ
                txtViTriUT.Text = hoSo.ViTriUngTuyen;
                dpNgayNopHS.SelectedDate = hoSo.NgayNopHS;
                txtLinkCV.Text = hoSo.LinkCV;
                txtGhiChuHS.Text = hoSo.GhiChu;
            }
            else
            {
                // Clear nếu không tìm thấy hồ sơ
                txtViTriUT.Clear();
                dpNgayNopHS.SelectedDate = null;
                txtLinkCV.Clear();
                txtGhiChuHS.Clear();
            }
        }

        private void BtnTiepNhanHS_Click(object sender, RoutedEventArgs e)
        {
            if (cboUVTiepNhan.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn ứng viên!");
                return;
            }

            int uvId = (int)cboUVTiepNhan.SelectedValue;
            var hoSo = _db.HoSoUngTuyens.FirstOrDefault(x => x.UngVienId == uvId && x.TrangThai == "Chờ tiếp nhận");

            if (hoSo == null)
            {
                MessageBox.Show("Không tìm thấy hồ sơ cần tiếp nhận!");
                return;
            }

            // Cập nhật ghi chú và chuyển trạng thái sang "Chờ duyệt"
            hoSo.GhiChu = txtGhiChuHS.Text;
            hoSo.TrangThai = "Chờ duyệt";

            // Xóa lịch phỏng vấn của ứng viên này
            var lichPV = _db.LichPVs.FirstOrDefault(x => x.UngVienId == uvId);
            if (lichPV != null)
            {
                _db.LichPVs.Remove(lichPV);
            }

            _service.Save(_db);
            LoadData(); // Load lại toàn bộ để cập nhật cả lịch PV

            // Xóa form
            cboUVTiepNhan.SelectedIndex = -1;
            txtViTriUT.Clear();
            dpNgayNopHS.SelectedDate = null;
            txtLinkCV.Clear();
            txtGhiChuHS.Clear();

            MessageBox.Show("Đã tiếp nhận hồ sơ thành công!");
        }

        // === Xử lý Duyệt hồ sơ ===
        private void BtnDuyetHS_Click(object sender, RoutedEventArgs e)
        {
            if (gridDuyetHS.SelectedItem is HoSoUngTuyen selectedHS)
            {
                var quyetDinh = (cboQuyetDinh.SelectedItem as ComboBoxItem)?.Content.ToString();
                if (string.IsNullOrEmpty(quyetDinh))
                {
                    MessageBox.Show("Vui lòng chọn quyết định duyệt!");
                    return;
                }

                selectedHS.TrangThai = quyetDinh;

                // Ghi đè ghi chú nếu có nhập
                if (!string.IsNullOrWhiteSpace(txtGhiChuDuyet.Text))
                {
                    selectedHS.GhiChu = txtGhiChuDuyet.Text;
                }

                _service.Save(_db);
                LoadHoSoData();

                txtGhiChuDuyet.Clear();
                cboQuyetDinh.SelectedIndex = -1;

                MessageBox.Show($"Đã cập nhật hồ sơ: {selectedHS.TenUngVien} - {quyetDinh}");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một hồ sơ trong danh sách!");
            }
        }

        // === Xử lý Lọc danh sách hồ sơ ===
        private void CboLocTrangThai_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (_db != null)
            {
                ApplyHoSoFilter();
            }
        }
    }
}