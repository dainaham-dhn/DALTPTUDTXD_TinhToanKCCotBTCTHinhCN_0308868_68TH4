using ETABSv1; // Thư viện API của ETABS
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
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

namespace DALTPTUDTXD_TinhToanKCCotBTCTHinhCN_0308868_68TH4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private cSapModel _etabsModel;
        private cHelper _etabsHelper;
        private object eItemTypeElm;
        private TextBlock TxtStatus; // Declare TxtStatus here

        public MainWindow()
        {
            InitializeComponent();
            TxtStatus = (TextBlock)this.FindName("TxtStatus"); // Initialize TxtStatus
        }

        // 1. Kết nối với phiên bản ETABS đang mở
        private void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _etabsHelper = new Helper();
                // Lấy đối tượng ETABS đang chạy
                cOAPI etabsObject = _etabsHelper.GetObject("CSI.ETABS.API.ETABSObject");
                _etabsModel = etabsObject.SapModel;

                TxtStatus.Text = "Đã kết nối thành công với ETABS!";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối ETABS: " + ex.Message);
            }
        }

        // 2. Lấy nội lực cột đang chọn
        private void BtnGetForce_Click(object sender, RoutedEventArgs e)
        {
            if (_etabsModel == null) return;

            string[] objNames = null;
            int numberItems = 0;

            // Lấy danh sách các Frame đang được chọn trong ETABS
            _etabsModel.SelectObj.GetSelected(ref numberItems, ref objNames);

            if (numberItems == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 cột trong ETABS!");
                return;
            }

            // Ví dụ: Lấy nội lực cho Object đầu tiên được chọn
            string name = objNames[0];
            int n = 0;
            string[] obj = null; string[] elm = null; string[] loadCase = null;
            string[] stepType = null; double[] stepNum = null;
            double[] p = null; double[] v2 = null; double[] v3 = null;
            double[] t = null; double[] m2 = null; double[] m3 = null;

            // Gọi hàm lấy nội lực (Frame Force)
            _etabsModel.Results.FrameForce(name, eItemTypeElm.Element, ref n, ref obj, ref elm,
                                          ref loadCase, ref stepType, ref stepNum,
                                          ref p, ref v2, ref v3, ref t, ref m2, ref m3);

            TxtStatus.Text = $"Đã lấy dữ liệu cho cột: {name}. Tổng số tổ hợp: {n}";
            // Tại đây bạn có thể đưa dữ liệu vào DataGrid hoặc Class tính toán
        }
    }
}

