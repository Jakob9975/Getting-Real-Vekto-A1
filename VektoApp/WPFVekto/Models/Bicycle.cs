using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace WPFVekto.Models
{
    public class Bicycle : INotifyPropertyChanged
    {
        private string _make;
        public string Make
        {
            get => _make;
            set
            {
                if (_make == value) return;
                _make = value;
                OnPropertyChanged();
            }
        }

        private string _model;
        public string Model
        {
            get => _model;
            set
            {
                if (_model == value) return;
                _model = value;
                OnPropertyChanged();
            }
        }

        private Customer _owner;
        public Customer Owner
        {
            get => _owner;
            set
            {
                if (_owner == value) return;
                _owner = value;
                OnPropertyChanged();
            }
        }

        public Bicycle(string make = null, string model = null, Customer owner = null)
        {
            _make = make;
            _model = model;
            _owner = owner;
        }

        public override string ToString()
        {
            return $"Make: {Make} Model: {Model} Owner {Owner}";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName = null)
        {
            if (PropertyChanged != null) 
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}