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
using System.Windows.Shapes;
using ETABSv1; // Thư viện API của ETABS


namespace DALTPTUDTXD_TinhToanKCCotBTCTHinhCN_0308868_68TH4.Views
{
    /// <summary>
    /// Interaction logic for KetNoiEtabsView.xaml
    /// </summary>
    public partial class KetNoiEtabsView : Window
    {
        public partial class MainWindow : Window
        {
            private cSapModel _etabsModel;

            public MainWindow()
            {
                InitializeComponent();
            }

            // Sự kiện đóng cửa sổ (Giống y hệt mẫu bạn gửi)
            private void Window_Closing(object sender, RoutedEventArgs e)
            {
                this.Close(); // Đóng cửa sổ ứng dụng
            }

            // Sự kiện kết nối ETABS
            private void MenuConnect_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    cHelper helper = new Helper();
                    cOAPI etabsObject = helper.GetObject("CSI.ETABS.API.ETABSObject");
                    _etabsModel = etabsObject.SapModel;
                    lblStatus.Text = "Đã kết nối thành công!";
                }
                catch
                {
                    MessageBox.Show("Hãy mở ETABS trước khi bấm kết nối.");
                }
            }

            // Sự kiện Lọc cột hình chữ nhật
            private void MenuFilterRect_Click(object sender, RoutedEventArgs e)
            {
                if (_etabsModel == null) return;

                int num = 0;
                string[] selectedNames = null;
                _etabsModel.SelectObj.GetSelected(ref num, ref selectedNames);

                if (num == 0)
                {
                    MessageBox.Show("Vui lòng chọn các cột trong ETABS trước.");
                    return;
                }

                List<object> rectColumns = new List<object>();

                foreach (string name in selectedNames)
                {
                    string propName = "", sRebar = "", sTie = "";
                    _etabsModel.FrameObj.GetSection(name, ref propName, ref sRebar, ref sTie);

                    // Kiểm tra xem có phải hình chữ nhật không
                    eFramePropType propType = eFramePropType.Text;
                    double t3 = 0, t2 = 0; // t3 là H, t2 là B
                    int color = 0; string notes = "", guid = "";

                    _etabsModel.PropFrame.GetRectangle(propName, ref propName, ref propType, ref t3, ref t2, ref color, ref notes, ref guid);

                    if (propType == eFramePropType.Rectangle)
                    {
                        // Lưu vào danh sách hiển thị
                        rectColumns.Add(new
                        {
                            TenCot = name,
                            B_mm = t2 * 1000,
                            H_mm = t3 * 1000,
                            Loai = "Hình chữ nhật"
                        });
                    }
                }

                dgvData.ItemsSource = rectColumns;
                lblStatus.Text = $"Đã tìm thấy {rectColumns.Count} cột hình chữ nhật.";
            }

            private void MenuCalc_Click(object sender, RoutedEventArgs e)
            {
                MessageBox.Show("Chức năng tính toán thép đang được cập nhật...");
            }
        } // <-- Added missing closing brace here
    } // <-- And here for KetNoiEtabsView
}
