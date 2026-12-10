using CommunityToolkit.Mvvm.Input;
using System.Windows.Navigation;

namespace ElevatorPanel.ViewModels
{
    public class ElevatorViewModel : ViewModelBase
    {
        private int _currentFloor;
        private string _message = "";

        public int CurrentFloor
        {
            get { return _currentFloor; }
            set { _currentFloor = value; OnPropertyChanged(); }
        }
        public string FloorName
        {
            get { return CurrentFloor == 0 ? "Ground Floor" : $"{CurrentFloor} Floor"; }
        }
        public string Message
        {
            get { return _message; }
            set { _message = value; OnPropertyChanged(); }
        }

        public RelayCommand UpCommand { get; }
        public RelayCommand DownCommand { get; }



        public ElevatorViewModel()
        {
            UpCommand = new RelayCommand(MoveUp);
            DownCommand = new RelayCommand(MoveDown);
        }



        public void MoveUp()
        {
            if (CurrentFloor < 5)
            {
                CurrentFloor++;
                Message = "";
            }
            else {
                Message = "This is the top floor.";
            }
        }

        public void MoveDown()
        {
            if (CurrentFloor > 1)
            {
                CurrentFloor++;
                Message = "";
            }
            else {
                Message = "This is the ground floor.";
            }
        }

    }
}
