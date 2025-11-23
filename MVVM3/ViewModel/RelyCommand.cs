using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MVVM3.ViewModel
{
    class RelyCommand : ICommand
    {
        private readonly Action _execute;

        public RelyCommand(Action execute)
        {
            _execute = execute;
        }


        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter)
        {
            _execute();
        }
    }
}
