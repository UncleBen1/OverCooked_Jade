using UnityEngine;
using System;

public interface IHasProgress
{
    public event EventHandler<OnProcessChangedChangedEventArgs> OnProcessChanged;
    public class OnProcessChangedChangedEventArgs : EventArgs
    {
        public float progressNormalized;
    }
}
