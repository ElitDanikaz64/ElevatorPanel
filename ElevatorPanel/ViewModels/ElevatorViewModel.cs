using CommunityToolkit.Mvvm.Input;
using System.Reflection;
using System.Windows.Navigation;

namespace ElevatorPanel.ViewModels
{
    public class ElevatorViewModel : ViewModelBase
    {
        private int _currentFloor;
        private string _message;
        private DoorState _door;
        private int _passengerCount;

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
        public int PassengerCount
        {
            get { return _passengerCount; }
            set 
            {
                if (_passengerCount - value < 0) return;

                _passengerCount = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalWeight));
            }
        }
        public int TotalWeight { get { return _passengerCount * 75; } }
        public bool IsOverLoaded { get { return TotalWeight > 400; } }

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
            DeclareValues();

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

        public void PassengerIn()
        {
            if (Door == DoorState.Closed)
            {
                Message = "Open the door first.";
            }
            else if (IsOverLoaded)
            {
                Message = "The elevator is overloaded.";
            }
            else
            {
                PassengerCount++;
                Message = string.Empty;
            }
        }
        public void PassengerOut()
        {
            if (Door == DoorState.Closed)
            {
                Message = "Open the door first.";
            }
            else if (PassengerCount == 0)
            {
                Message = "The elevator is empty.";
            }
            else
            {
                PassengerCount--;
                Message = string.Empty;
            }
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
        private void DeclareValues()
        {
            _message = "";
            _passengerCount = 0;
        }
    }
}
