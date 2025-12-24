using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using System.Collections.Generic;
using UnityEngine;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance;
    public string firebaseUrl = "";  // Please dont use this URL, if you found one here, As this is my personal firebase project
    public List<LocationEntry> savedLocations = new();
    private FirebaseDatabase database;
    public bool isReady = false;

    void Awake() => Instance = this;

    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                database = FirebaseDatabase.GetInstance(firebaseUrl);
                isReady = true;
                Debug.Log("Firebase is Ready");
            }
            else
            {
                Debug.LogError("Could not resolve Firebase dependencies: " + dependencyStatus);
            }
        });
    }

    public void SaveLocation(string name, double lat, double lon)
    {
        if (database == null)
        {
            Debug.LogError("Firebase database not initialized yet.");
            return;
        }

        string key = System.Guid.NewGuid().ToString();
        var entry = new LocationEntry(name, lat, lon);
        string json = JsonUtility.ToJson(entry);
        database.RootReference.Child("locations").Child(key).SetRawJsonValueAsync(json);
    }

    public void LoadLocations(System.Action<List<LocationEntry>> callback)
    {
        if (database == null)
        {
            Debug.LogError("Firebase database not initialized yet.");
            return;
        }

        database.GetReference("locations").GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                Debug.LogError("Failed to load locations: " + task.Exception);
                return;
            }

            DataSnapshot snap = task.Result;
            var locations = new List<LocationEntry>();

            foreach (var child in snap.Children)
            {
                var json = child.GetRawJsonValue();
                Debug.Log("Raw JSON: " + json);
                var entry = JsonUtility.FromJson<LocationEntry>(json);
                locations.Add(entry);
            }

            savedLocations = locations;
            Debug.Log("Loaded entries count: " + locations.Count);
            callback?.Invoke(savedLocations);
        });
    }
}
