using QuanLyQuanCafe.DAO;

namespace QuanLyQuanCafe.BUS
{
    public class BillBUS
    {
        private static BillBUS instance;
        public static BillBUS Instance
        {
            get { if (instance == null) instance = new BillBUS(); return instance; }
            private set { instance = value; }
        }
        private BillBUS() { }

        // Lấy ID của Hóa đơn chưa thanh toán theo ID Bàn (Nếu không có trả về -1)
        public int GetUncheckBillByTableID(int id)
        {
            return BillDAO.Instance.GetUnCheckBillByTableId(id);
        }

        // Tạo hóa đơn mới cho Bàn
        public void InsertBill(int id)
        {
            BillDAO.Instance.InsertBill(id);
        }

        // Lấy ID của hóa đơn vừa mới được tạo lớn nhất
        public int GetMaxIDBill()
        {
            return BillDAO.Instance.GetMaxBillId();
        }
        public void CheckOut(int idBill)
        {
            DAO.BillDAO.Instance.CheckOut(idBill);
        }
    }
}