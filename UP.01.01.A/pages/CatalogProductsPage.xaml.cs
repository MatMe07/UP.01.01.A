using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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

namespace UP._01._01.A.pages
{
    /// <summary>
    /// Логика взаимодействия для CatalogProductsPage.xaml
    /// </summary>
    public partial class CatalogProductsPage : Page, INotifyPropertyChanged
    {
        public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();
        public List<string> SortingLst { get; set; }
        public List<string> FiltringLst { get; set; }
        private List<Product> _allProducts;
        //public List<string>
        private bool IsAuth;
        private string txtSearch = "";
        public string TxtSearch
        {
            get
            {
                return txtSearch;
            }
            set
            {
                txtSearch = value;
                Sorting();
                OnPropertyChanged(nameof(TxtSearch));
            }
        }

        public CatalogProductsPage()
        {
            DataContext = this;
            InitializeComponent();

        }

        public void Sorting()
        {


        }



        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void RefreshData()
        {
            _allProducts = Core.context.Products.ToList();

            Products.Clear();
            foreach (Product product in _allProducts)
            {
                Products.Add(product);
            }
            Sorting();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //if (UserData.IsAuth)
            //{
            btnOrder.Visibility = UserData.IsAuth && UserData.User.RoleID != 1 ? Visibility.Visible : Visibility.Collapsed;
            //}
            RefreshData();

            //btnBack.Visibility =  UserData.IsAuth ? Visibility.Collapsed : Visibility.Visible;
            btnCreateProuduct.Visibility = UserData.User?.IsAdmin ?? false ? Visibility.Visible : Visibility.Collapsed;
            stckPanelPoisk.Visibility = (UserData.IsAuth && UserData.User?.RoleID != 1) ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!UserData.User?.IsAdmin ?? true) return;
            Product product = (sender as ListBox).SelectedItem as Product;


        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            UserData.User = null;

            NavigationService.GoBack();
        }

        private void btnCreateProuduct_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnOrder_Click(object sender, RoutedEventArgs e)
        {

        }
    }

}
