using System;
using UnityEngine;

public class StoveCounterVisual : MonoBehaviour
{
    [SerializeField] private StoveCounter stoveCounter;
    [SerializeField] private GameObject stoveOnGameObject;
    [SerializeField] private GameObject particlesGameObject;

    public void Start()
    {
        stoveCounter.OnProcessChanged += StoveCounter_OnStateChanged;
    }

    private void StoveCounter_OnStateChanged(object sender, IHasProgress.OnProcessChangedChangedEventArgs e)
    {
        bool showVisual = e.progressNormalized > 0f;
        stoveOnGameObject.SetActive(showVisual);
        particlesGameObject.SetActive(showVisual);
        
    }
}
