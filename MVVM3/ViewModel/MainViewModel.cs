using MVVM3.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MVVM3.ViewModel
{
    class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public Person  Person { get; set; }= new Person();
        private string _summary;

        public string Summary
        {
            get { return _summary; }
            set 
            {
                _summary = value;
                OnPropertyChanged(nameof(Summary));
            
            }
        }





        public ICommand ShowSummaryCommand { get; }

        public MainViewModel()
        {
            ShowSummaryCommand = new RelyCommand(ShowSummary);
        }

        private void ShowSummary()
        {
            Summary=
                $"Hello {Person.Name}!\n" +
                $"Favourite Color is: {Person.Age}\n" 
                ;
        }

    }
}
