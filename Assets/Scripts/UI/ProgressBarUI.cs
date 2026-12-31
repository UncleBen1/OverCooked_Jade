using System;
using UnityEngine;
using UnityEngine.UI;
public class ProgressBarUI : MonoBehaviour
{
    // Get the HasProgress and ProgressBarImage from the inspector
    // Interface  Cant be serialized, so we need to use a MonoBehaviour that implements the interface
    [SerializeField] private GameObject hasProgressGameObject;
    [SerializeField] private Image barImage;

    private IHasProgress hasProgress;

    private void Start()
    {
        hasProgress = hasProgressGameObject.GetComponent<IHasProgress>();
        if(hasProgress == null)
        {
            Debug.LogError("hasProgressGameObject does not have a component that implements IHasProgress");
        }
        hasProgress.OnProcessChanged += HasProgress_OnProgressChanged;
        barImage.fillAmount = 0f;
        Hide();
    }

    private void HasProgress_OnProgressChanged(object sender, IHasProgress.OnProcessChangedChangedEventArgs e)
    {
        // Give the progress bar a value between 0 and 1, representing the cutting progress
        barImage.fillAmount = e.progressNormalized;
        if (barImage.fillAmount > 0f && barImage.fillAmount < 1f)
        {
            Show();
        }
        else
        {
            Hide();
        }
    }
    
    private void Hide()
    {
        gameObject.SetActive(false);
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }
}
