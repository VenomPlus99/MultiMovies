using MultiMovies.Lib;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiMovies.ViewModels
{
    public class Test
    {
        public Test() {
            test();
        }

        private async void test()
        {
            var movieDetails = await APIManager.Instance.SearchMovies("Venom");
        }
    }
}
