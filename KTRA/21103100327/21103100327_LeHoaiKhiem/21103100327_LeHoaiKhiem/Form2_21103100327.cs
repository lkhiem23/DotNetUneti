using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _21103100327_LeHoaiKhiem
{
    public partial class Form2_21103100327 : Form
    {
        private List<NhanVien> danhSachNhanVien;

        public Form2_21103100327(List<NhanVien> danhSach)
        {
            InitializeComponent();
            danhSachNhanVien = danhSach;
            // Thêm các lựa chọn vào ComboBox GioiTinh
            cbGioiTinh.Items.AddRange(new string[] { "Nam", "Nữ" });

            // Thêm các lựa chọn vào ComboBox DanToc
            cbDanToc.Items.AddRange(new string[] { "Kinh", "Nùng", "Tày", "Dao" });
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation = openFileDialog.FileName; // Đường dẫn đầy đủ của ảnh
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            NhanVien nv = new NhanVien
            {
                MaNV = txtMaNV.Text,
                HoTen = txtLeHoaiKhiem.Text,
                NamSinh = dateNamSinh.Value,
                GioiTinh = cbGioiTinh.Text,
                BoPhan = txtBoPhan.Text,
                ChucVu = txtChucVu.Text,
                HopDong = txtHopDong.Text,
                DiaChi = txtDiaChi.Text,
                Anh = pictureBox1.ImageLocation
            };

            danhSachNhanVien.Add(nv); // Thêm nhân viên vào danh sách
            this.DialogResult = DialogResult.OK; // Đặt DialogResult
            this.Close(); // Đóng Form2
        }

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            // Chỉ gọi btnLuu_Click một lần
            btnLuu_Click(sender, e);

            // Xóa dữ liệu chỉ sau khi đã lưu thành công
            txtMaNV.Clear();
            txtLeHoaiKhiem.Clear();
            txtBoPhan.Clear();
            txtChucVu.Clear();
            txtHopDong.Clear();
            txtDiaChi.Clear();
            pictureBox1.ImageLocation = null;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtMaNV.Clear();
            txtLeHoaiKhiem.Clear();
            txtBoPhan.Clear();
            txtChucVu.Clear();
            txtHopDong.Clear();
            txtDiaChi.Clear();
            pictureBox1.ImageLocation = null;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
