using UnityEngine;

public class PlayerControllerSwitcher : MonoBehaviour
{
    private CurrentSceneControlables _controlables;

    private void OnEnable()
    {
        
    }

    private void Start()
    {
        if (ServiceProvider.Instance)
            _controlables = ServiceProvider.Instance.CurrentSceneControlables;
    }

    private void OnDisable()
    {
        
    }

    private void SwitchPlayerController()
    {
        if (!_controlables)
            return;


    }
}