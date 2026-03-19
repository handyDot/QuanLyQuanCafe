using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public partial class thanhtoancfe : Form
    {
        private int currentTableId;
        private double tongTienHoaDon = 0;
        private double tienSauGiamGia = 0;
        public thanhtoancfe(int tableId)
        {
            InitializeComponent();
            this.currentTableId = tableId;
        }
        void LoadBillAndCalculateTotal()
        {
            System.Data.DataTable data = DAO.BillInfoDAO.Instance.GetListBillInfoByTable(currentTableId);
            // 2. Đổ dữ liệu vào bảng trắng 
            tblBill.DataSource = data;

            // 3. Vòng lặp tính Tổng tiền
            tongTienHoaDon = 0;
            foreach (System.Data.DataRow row in data.Rows)
            {
                tongTienHoaDon += Convert.ToDouble(row["TotalPrice"].ToString());
            }
            tienSauGiamGia = tongTienHoaDon;
            txtTIenCanThanhToan.Text = tienSauGiamGia.ToString("N0");
        }

        private void txttongtien_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnapdung_Click(object sender, EventArgs e)
        {
            try
            {
                double phanTramGiam = 0;
                if (!string.IsNullOrEmpty(txtGiamGia.Text))
                {
                    phanTramGiam = Convert.ToDouble(txtGiamGia.Text);
                }
                if (phanTramGiam < 0 || phanTramGiam > 100)
                {
                    MessageBox.Show("Phần trăm giảm giá phải từ 0 đến 100!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                tienSauGiamGia = tongTienHoaDon - (tongTienHoaDon * phanTramGiam / 100);
                txtTIenCanThanhToan.Text = tienSauGiamGia.ToString("N0");
                txtTienKhachTra.Clear();
                txtTienThua.Clear();
            }
            catch
            {
                MessageBox.Show("Vui lòng chỉ nhập số vào ô Giảm giá!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void thanhtoancfe_Load(object sender, EventArgs e)
        {
            this.LoadBillAndCalculateTotal();
        }

        private void txtTienKhachTra_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy số tiền khách đưa
                double tienKhachDua = 0;
                if (!string.IsNullOrEmpty(txtTienKhachTra.Text))
                {
                    tienKhachDua = Convert.ToDouble(txtTienKhachTra.Text);
                }
                // 2. Lấy số tiền khách đưa trừ đi Tổng tiền hóa đơn 
                double tienThua = tienKhachDua - tienSauGiamGia;

                // 3. Hiển thị kết quả ra ô Tiền Thừa
                if (tienThua >= 0)
                {
                    txtTienThua.Text = tienThua.ToString("N0"); 
                }
                else
                {
                    txtTienThua.Text = "Khách đưa thiếu!";
                }
            }
            catch
            {
                txtTienThua.Text = "Vui lòng chỉ nhập số!";
            }
        }

        private void btnthanhtoan_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thanh toán hóa đơn này?", "Xác nhận", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                int idBill = BUS.BillBUS.Instance.GetUncheckBillByTableID(currentTableId);

                if (idBill != -1)
                {
                    BUS.BillBUS.Instance.CheckOut(idBill);

                    MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
        }
    }
}
