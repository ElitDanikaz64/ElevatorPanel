using CommunityToolkit.Mvvm.Input;
using System.Windows.Navigation;

namespace ElevatorPanel.ViewModels
{
    public class ElevatorViewModel : ViewModelBase
    {
        private int _currentFloor;
        private string _message = "";
        private DoorState _door;

        public int CurrentFloor
        {
            get { return _currentFloor; }
            set { _currentFloor = value; OnPropertyChanged(); }
        }
        public string FloorName
        {
            get 
            { 
                if (CurrentFloor == 0)
                {
                    return "Ground Floor";
                }
                else if (CurrentFloor == 5)
                {
                    return "Top Floor";
                }
                else
                {
                    return $"{CurrentFloor} Floor";
                }
            }
        }
        public string Message
        {
            get { return _message; }
            set { _message = value; OnPropertyChanged(); }
        }
        public DoorState Door
        {
            get { return _door; }
            set { _door = value; OnPropertyChanged(); }
        }

        // StringFormat replacement
        public string DoorStatusMessage 
        {
            get
            {
                if (Door == DoorState.Opened)
                    return "Door: Opened";
                else
                    return "Door: Closed";
            }
        }

        public RelayCommand UpCommand { get; }
        public RelayCommand DownCommand { get; }
        public RelayCommand OpenDoorCommand { get; }
        public RelayCommand CloseDoorCommand { get; }



        public ElevatorViewModel()
        {
            UpCommand = new RelayCommand(MoveUp);
            DownCommand = new RelayCommand(MoveDown);
            OpenDoorCommand = new RelayCommand(OpenDoor);
            CloseDoorCommand = new RelayCommand(CloseDoor);
        }



        public void MoveUp()
        {
            if (!IsReadyToMove()) return;

            if (CurrentFloor < 5)
            {
                CurrentFloor++;
                Message = "";
            }
            else {
                Message = "This is the top floor.";
            }
            OnPropertyChanged(nameof(FloorName));
        }

        public void MoveDown()
        {
            if (!IsReadyToMove()) return;

            if (CurrentFloor > 1) // because 1th floor is not the ground floor
            {
                CurrentFloor--;
                Message = "";
            }
            else {
                Message = "This is the ground floor.";
            }
            OnPropertyChanged(nameof(FloorName));
        }

        public void OpenDoor()
        {
            Door = DoorState.Opened;
            Message = "";
            OnPropertyChanged(nameof(DoorStatusMessage));
        }

        public void CloseDoor()
        {
            Door = DoorState.Closed;
            Message = "";
            OnPropertyChanged(nameof(DoorStatusMessage));
        }



        private bool IsReadyToMove()
        {
            if (Door != DoorState.Closed)
            {
                Message = "Close the door first.";
                return false;
            }
            return true;
        }
    }
}
