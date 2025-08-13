using MultiMovies.Lib;
using MultiMovies.ViewModels;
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
    public partial class SearchPage : Page
    {
        public SearchPage()
        {
            InitializeComponent();
            DataContext = SearchPageViewModel.Instance;
        }

        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            string query = SearchBox.Text;
            var vm = SearchPageViewModel.Instance;
            await vm.PerformSearch(query);

            this.NavigationService.Navigate(new SearchPage());
        }

        private void Movie_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var movie = btn.DataContext as TMDBSearchResult;

            var watchPage = new WatchPage(movie);
            this.NavigationService.Navigate(watchPage);
        }
    }
}
