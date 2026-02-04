using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MVVM_Practice.MVVM.ViewModel
{
    internal class SearchText
    {

        public ICommand SearchCommand { get; set; }


        public SearchText()
        {
            SearchCommand = new Command<string>((RecievedData) => 
            {


                Application.Current.MainPage.DisplayAlert("Title", $"you typed{RecievedData}", "Okay");
            
            
            });
        }

    }
}
