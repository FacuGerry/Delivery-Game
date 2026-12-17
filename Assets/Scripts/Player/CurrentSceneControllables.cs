using UnityEngine;

public class CurrentSceneControlables : MonoBehaviour
{
    private GameObject _player;
    private GameObject _vehicle;

    public void SetPlayer(GameObject newPlayer) => _player = newPlayer;
    public void SetVehicle(GameObject newVehicle) => _vehicle = newVehicle;
    public GameObject GetPlayer() => _player;
    public GameObject GetVehicle() => _vehicle;
}