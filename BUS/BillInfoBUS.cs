using QuanLyQuanCafe.DAO;

namespace QuanLyQuanCafe.BUS
{
    public class BillInfoBUS
    {
        private static BillInfoBUS instance;
        public static BillInfoBUS Instance
        {
            get { if (instance == null) instance = new BillInfoBUS(); return instance; }
            private set { instance = value; }
        }
        private BillInfoBUS() { }

        // Nhét món ăn và số lượng vào Hóa đơn
        public void InsertBillInfo(int idBill, int idFood, int count)
        {
            BillInfoDAO.Instance.InsertBillInfo(idBill, idFood, count);
        }
    }
}