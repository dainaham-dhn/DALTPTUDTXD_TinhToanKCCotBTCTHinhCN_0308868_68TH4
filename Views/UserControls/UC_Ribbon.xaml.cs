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

namespace DALTPTUDTXD_TinhToanKCCotBTCTHinhCN_0308868_68TH4.Views.UserControls
{
    /// <summary>
    /// Interaction logic for UC_Item.xaml
    /// </summary>
    public partial class UC_Item : Window
    {
        public UC_Item()
        {
            InitializeComponent();
        }

        private void MenuConnect_Click(object sender, RoutedEventArgs e)
        {
            KetNoiEtabsView ketNoiEtabsView = new KetNoiEtabsView();
            ketNoiEtabsView.ShowDialog();
        }
    }
}
