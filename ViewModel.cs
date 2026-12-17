using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;

namespace larisszaWpfRudolf
{
   
        internal class ViewModel : ViewModelBase
        {
            private readonly Model _model;
            private ObservableCollection<string> _reindersList;
            public ObservableCollection<string> ReinderList
            {
                get { return _reindersList; }
                set { _reindersList = value; OnPropertyChanged(nameof(ReinderList)); }
            }
            public ViewModel(Model model)
            {
                _model = model;
                _reindersList = new ObservableCollection<string>(_model.LoadReinders());
            }
            private string _newItem;
            public string NewItem
            {
                get { return _newItem; }
                set { _newItem = value; OnPropertyChanged(nameof(NewItem)); }
            }
        public RelayCommand _addcommand
        {
            get { return new RelayCommand(Add); }

            private set{

        }
        }
        private void Add()
        {
            if(NewItem != null && !string.IsNullOrWhiteSpace(NewItem))
            {
                ReinderList.Add(NewItem.Trim());
                ReinderList.ToList();
                NewItem = string.Empty;
            }
        }
        public RelayCommand AddCommand => new RelayCommand(Add);

        private string? _selectedItem;
        public string? SelectedItem
        {
            get { return _selectedItem; }
            set { _selectedItem = value; OnPropertyChanged(nameof(SelectedItem)); 
            
            DeleteCommand.NotifyCanExecuteChanged();
            ClearCommand.NotifyCanExecuteChanged();

            }
         
        }
        public void Delete()
        {
            if (SelectedItem != null)
            {
                ReinderList.Remove(SelectedItem);
                _model.SaveReinders(new List<string>(ReinderList).ToList());
                SelectedItem = null;
            }
        }
        
        private bool canDelete()
        {
            if(SelectedItem != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public RelayCommand DeleteCommand => new RelayCommand(Delete);

        private void Clear() {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to clear the list?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.No)
            {
                return;
            }
            ReinderList.Clear();
            SelectedItem = null;
            _model.SaveReinders(new List<string>(ReinderList).ToList());

           
        }
        private bool canClear()
        {
            if (ReinderList.Count > 0)
            {
                return true;
                
            }
            else
            {
                return false;
            }
        }
        public RelayCommand ClearCommand => new RelayCommand(Clear, canClear);

    }
}


