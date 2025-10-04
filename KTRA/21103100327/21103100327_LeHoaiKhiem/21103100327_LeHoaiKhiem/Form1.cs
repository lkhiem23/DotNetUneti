using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;


namespace _21103100327_LeHoaiKhiem
{
    public partial class Form1 : Form
    {
        private List<NhanVien> danhSachNhanVien;
        private int viTriHienTai = -1;
        private const string filePath = "nhanvien.json";
        
        public Form1()
        {
            InitializeComponent();
            danhSachNhanVien = DocDanhSachNhanVien(filePath);
            CapNhatDataGridView();
            HienThiThongTinNhanVien();
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
        }

        private void CapNhatDataGridView()
        {
            dataGridView1.DataSource = null; // Reset lại DataGridView
            dataGridView1.DataSource = danhSachNhanVien; // Gán lại danh sách
        }

        private List<NhanVien> DocDanhSachNhanVien(string filePath)
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                return JsonConvert.DeserializeObject<List<NhanVien>>(json) ?? new List<NhanVien>();
            }
            return new List<NhanVien>();
        }

        private void LuuDanhSachNhanVien()
        {
            string json = JsonConvert.SerializeObject(danhSachNhanVien, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        private void HienThiThongTinNhanVien()
        {
            if (danhSachNhanVien.Count == 0 || viTriHienTai < 0) return; // Kiểm tra chỉ số hợp lệ

            var nv = danhSachNhanVien[viTriHienTai];
            richTextBox1.Text = $"Mã nhân viên: {nv.MaNV}\nHọ và tên: {nv.HoTen}\n" +
                                $"Năm sinh: {nv.NamSinh:dd/MM/yyyy}\nGiới tính: {nv.GioiTinh}\n" +
                                $"Bộ phận: {nv.BoPhan}\nChức vụ: {nv.ChucVu}\n" +
                                $"Hợp đồng: {nv.HopDong}\nĐịa chỉ: {nv.DiaChi}";

            // Kiểm tra và hiển thị ảnh nếu tồn tại
            if (!string.IsNullOrEmpty(nv.Anh) && File.Exists(nv.Anh))
            {
                pictureBox1.Image = Image.FromFile(nv.Anh);
            }
            else
            {
                pictureBox1.Image = null; // Xóa ảnh nếu không tồn tại
            }
        }

        private void btnLui_Click(object sender, System.EventArgs e)
        {
            if (viTriHienTai > 0)
            {
                viTriHienTai--;
                HienThiThongTinNhanVien();
            }
        }

        private void btnTien_Click(object sender, System.EventArgs e)
        {
            if (viTriHienTai < danhSachNhanVien.Count - 1)
            {
                viTriHienTai++;
                HienThiThongTinNhanVien();
            }
        }

        private void btnThem_Click(object sender, System.EventArgs e)
        {
            Form2_21103100327 form2 = new Form2_21103100327(danhSachNhanVien);
            form2.ShowDialog(); // Mở Form2 để thêm nhân viên
            CapNhatDataGridView(); // Cập nhật DataGridView sau khi Form2 đã đóng
        }

        private void btnXoa_Click(object sender, System.EventArgs e)
        {
            if (viTriHienTai >= 0 && viTriHienTai < danhSachNhanVien.Count)
            {
                danhSachNhanVien.RemoveAt(viTriHienTai);

                // Điều chỉnh vị trí hiện tại sau khi xóa
                if (viTriHienTai >= danhSachNhanVien.Count)
                    viTriHienTai = danhSachNhanVien.Count - 1;

                HienThiThongTinNhanVien();
                CapNhatDataGridView();
                LuuDanhSachNhanVien();

                // Đặt dòng chọn trong DataGridView
                if (viTriHienTai >= 0 && danhSachNhanVien.Count > 0)
                {
                    dataGridView1.CurrentCell = dataGridView1.Rows[viTriHienTai].Cells[0];
                }
            }

        }

        private void btnThoat_Click(object sender, System.EventArgs e)
        {

            Close();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < danhSachNhanVien.Count)
            {
                viTriHienTai = e.RowIndex; // Cập nhật vị trí hiện tại
                HienThiThongTinNhanVien(); // Hiển thị thông tin trong richTextBox
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
