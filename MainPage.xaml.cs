
using MVVM_Practice.MVVM.ViewModel;

namespace MVVM_Practice
{
    public partial class MainPage : ContentPage
    {
       

        public MainPage()
        {
            InitializeComponent();
            BindingContext = new SearchText();
        }


    }
}
