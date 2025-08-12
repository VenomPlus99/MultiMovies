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

namespace MultiMovies.Views
{
    /// <summary>
    /// Interaction logic for Loading.xaml
    /// </summary>
    public partial class Loading : UserControl
    {
        public Loading()
        {
            InitializeComponent();
            
            if((bool)GetValue(IsLoading))
            {
                LoadingBlock.Visibility = Visibility.Collapsed;
            }
        }

        public void LoadingStart() { 
                LoadingBlock.Visibility = Visibility.Visible;
        }
        public void LoadingEnd() { 
                LoadingBlock.Visibility = Visibility.Collapsed;
        }

        public static readonly DependencyProperty IsLoading = DependencyProperty.Register("IsLoading", typeof(bool), typeof(Loading), new PropertyMetadata(false));
    }
}
