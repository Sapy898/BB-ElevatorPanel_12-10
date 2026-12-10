using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.ViewModels
{
    public class ElevatorViewModel : ViewModelBase
    {
        private int _currentFloor = 0;
        private Doorstate _door;
        private int _passengerCount;
        public int PassengerCount
        {
            get { return _passengerCount; }
            set
            {
                _passengerCount = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalWeight));
                OnPropertyChanged(nameof(WeightColor));
            }
        }
        public int TotalWeight { get { return _passengerCount * 75; } }
        public bool IsOverLoaded { get { return TotalWeight > 400; } }
        public Doorstate Door
        {
            get { return _door; }
            set
            {
                _door = value;
                OnPropertyChanged(nameof(Door));
            }
        }
        public int CurrentFloor
        {
            get { return _currentFloor; }
            set
            {
                _currentFloor = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FloorName));
            }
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
                    return $"Floor {CurrentFloor}";

                }
            }
        }

        private string _message = " ";
        public string Message
        {
            get { return _message; }
            set
            {
                _message = value;
                OnPropertyChanged(nameof(Message));
            }
        }

        public RelayCommand UpCommand { get; }
        public RelayCommand DownCommand { get; }

        public RelayCommand OpenDoorCommand { get; }
        public RelayCommand CloseDoorCommand { get; }
        
        public RelayCommand PassangerInCommand { get; }
        public RelayCommand PassangerOutCommand { get; }


        public ElevatorViewModel()
        {
            UpCommand = new RelayCommand(MoveUp);
            DownCommand = new RelayCommand(() => MoveDown());

            OpenDoorCommand = new RelayCommand(OpenDoor);
            CloseDoorCommand = new RelayCommand(CloseDoor);

            PassangerInCommand = new RelayCommand(PassengerIn);
            PassangerOutCommand = new RelayCommand(PassengerOut);

        }

        public void MoveUp()
        {
            if (!IsReadyToMove())
                return;
            
            if (CurrentFloor < 5)
            {
                CurrentFloor++;
                Message = string.Empty;
            }
            Message = "This is the ground floor";
        }
        public void MoveDown()
        {
            if (!IsReadyToMove())
                return;

            if (CurrentFloor > 0)
            {
                CurrentFloor--;
                Message = string.Empty;
            }
            Message = "This is the ground floor";
        }

        public void OpenDoor()
        {
            Door = Doorstate.Open;
            Message = string.Empty;
        }
        public void CloseDoor()
        {
            Door = Doorstate.Closed;
            Message = string.Empty;
        }

        private bool IsReadyToMove()
        {
            if (IsOverLoaded)
            {
                Message = "The elevator is overloaded";
                return false;
            }
            else if(Door == Doorstate.Open)
            {
                Message = "Close the door first";
                return false;
            }
                return true;
        }

        public string WeightColor { get { return IsOverLoaded ? "Red" : "Black"; } }

        public void PassengerIn()
        {
            if(Door == Doorstate.Closed)
            {
                Message = "Open the door first";
            }
            else if (IsOverLoaded)
            {
                Message = "The elevator is overloaded";
            }
            else
            {
                PassengerCount++;
                Message = string.Empty;
            }
        }
        public void PassengerOut()
        {
            if (Door == Doorstate.Closed)
            {
                Message = "Open the door first";
            }
            else if (PassengerCount ==0)
            {
                Message = "The elevator is empty";
            }
            else
            {
                PassengerCount--;
                Message = string.Empty;
            }
        }
    }
}
