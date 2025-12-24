using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Android;
using static UnityEngine.EventSystems.EventTrigger;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public GameObject panel;
    public TMP_InputField nameField, latField, lonField;
    public Button spawnButton;
    public Transform tableParent;
    public GameObject rowPrefab;
    public ARSpawner spawner;
    public Button refreshButton;

    void Start()
    {
        if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
        {
            Permission.RequestUserPermission(Permission.Camera);
        }
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
        }
        
        StartCoroutine(GetFirebase());
    }

    IEnumerator GetFirebase()
    {
        Debug.Log("Firebase Ready: " + FirebaseManager.Instance.isReady);
        yield return new WaitUntil(() => FirebaseManager.Instance.isReady);
        yield return new WaitForSeconds(2f);
        while (Input.location.status != LocationServiceStatus.Running)
            yield return null;
        LoadAndSpawnSavedLocations();
    }

    public void OnSpawnClicked()
    {
        string name = nameField.text;
        double lat = double.Parse(latField.text);
        double lon = double.Parse(lonField.text);

        FirebaseManager.Instance.SaveLocation(name, lat, lon);

        var entry = new LocationEntry(name, lat, lon);
        spawner.SetTargets(new List<LocationEntry> { entry }); 

        panel.SetActive(false);
    }

    public void LoadAndSpawnSavedLocations()
    {
        if (!FirebaseManager.Instance.isReady) return;

        FirebaseManager.Instance.LoadLocations(entries =>
        {
            spawner.SetTargets(entries);
        });
    }
}