using System;
using System.Collections;
using System.Collections.Generic;
using Mapbox.Unity.Map;
using Microsoft.Geospatial;
using Microsoft.Maps.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UserLocation : MonoBehaviour
{
    public MapRenderer map;
    [NonSerialized] public double lon;
    [NonSerialized] public double lat;
    private double alt;
    public TMP_Text debugText;
    private int i = 0;
    private float elapsedTime = 0;
    private bool isStarting = true;
    private Vector3 initialpos;
    private Vector3 finalPos;
    private Vector3 previousPos;
    private LatLon previousLatLon;
    private LatLon currentLatLon;
    private bool isDebugLocationOn;
    public Image debugLocationButton;
    private float compassValue;
    public GameObject compass;
    public AbstractMap newMap;

    void Start()
    {
        StartCoroutine("GetLocation");
    }

    IEnumerator GetLocation(){
        // Check if the user has location service enabled.
        if (!Input.location.isEnabledByUser)
            Debug.Log("Location not enabled on device or app does not have permission to access location");

        // Starts the location service.
        Input.location.Start(1f, 0.1f);
        Input.compass.enabled = true;

        // Waits until the location service initializes
        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1);
            maxWait--;
        }

        // If the service didn't initialize in 20 seconds this cancels location service use.
        if (maxWait < 1)
        {
            Debug.Log("Timed out");
            yield break;
        }

        InvokeRepeating("UpdateLocation", 0.2f, 1f);

        // Stops the location service if there is no need to query location updates continuously.
        //Input.location.Stop();
    }

    private void UpdateLocation(){
        // If the connection failed this cancels location service use.
        previousLatLon = currentLatLon;
        if (Input.location.status == LocationServiceStatus.Failed)
        {
            Debug.LogError("Unable to determine device location");
        }
        else // If the connection succeeded, this retrieves the device's current location and displays it in the Console window.
        {
            if(Input.location.status == LocationServiceStatus.Running){
                i++;
                if(!isDebugLocationOn){
                    var lastData = Input.location.lastData;
                    lat = lastData.latitude;
                    lon = lastData.longitude;
                    alt = lastData.altitude;
                }
                else{
                    lat = UnityEngine.Random.Range(36.6044425964355f, 36.60445f);
                    lon = UnityEngine.Random.Range(-6.23178243f, -6.23178f);
                }
                elapsedTime = 0;
                //Debug.Log("Located " + i + " times");
                //debugText.text = "Located " + i + " times\nLat: " + lat + "\nlon: " + lon + "\nalt: " + alt + "\nComprass: " + compassValue + "º";
                //debugText.color = Color.green;

                if(isStarting && lat != 0 && lon != 0){
                    newMap.UpdateMap(new Mapbox.Utils.Vector2d(lat, lon), newMap.Zoom);
                    newMap.transform.position = new Vector3(0, 0, 0);
                    isStarting = false;
                }
            }
            else{
                lat = UnityEngine.Random.Range(36.6044425964355f, 36.60455f);
                lon = UnityEngine.Random.Range(-6.23178243f, -6.23188f);
                //debugText.text = "Couldnt Locate " + i + " times\nLat: " + lat + "\nlon: " + lon + "\nalt: " + alt + "\nPreviousLatLon: " + (float)previousLatLon.LatitudeInDegrees + ", " + (float)previousLatLon.LongitudeInDegrees + "\nCompass: " + compassValue + "º";
                elapsedTime = 0;
                //debugText.color = Color.red;
            }
            initialpos = transform.position;
            currentLatLon = new LatLon(lat, lon);
            finalPos = new Vector3(map.TransformLatLonAltToWorldPoint(new LatLonAlt(lat, lon, -6.81)).x, map.TransformLatLonAltToWorldPoint(new LatLonAlt(lat, lon, -6.81)).y, -6);

        }
    }
    
    void Update()
    { 
        if(previousLatLon != currentLatLon){
            elapsedTime += Time.deltaTime;
            lat = Vector2.Lerp(new Vector2((float)previousLatLon.LongitudeInDegrees, (float)previousLatLon.LatitudeInDegrees), new Vector2((float)currentLatLon.LongitudeInDegrees, (float)currentLatLon.LatitudeInDegrees), elapsedTime / 0.9f).y;
            lon = Vector2.Lerp(new Vector2((float)previousLatLon.LongitudeInDegrees, (float)previousLatLon.LatitudeInDegrees), new Vector2((float)currentLatLon.LongitudeInDegrees, (float)currentLatLon.LatitudeInDegrees), elapsedTime / 0.9f).x;
        }         
        //transform.position = new Vector3(map.TransformLatLonAltToWorldPoint(new LatLonAlt(lat, lon, -6.81)).x, map.TransformLatLonAltToWorldPoint(new LatLonAlt(lat, lon, -6.81)).y, -6);
        transform.position = new Vector3(newMap.GeoToWorldPosition(new Mapbox.Utils.Vector2d(lat, lon)).x, 100, newMap.GeoToWorldPosition(new Mapbox.Utils.Vector2d(lat, lon)).z);
        compassValue = Input.compass.magneticHeading;
        transform.eulerAngles = new Vector3(90, 0, Mathf.Round(-compassValue));
    }

    public void onPressDebugoLocationButton(){
        if(isDebugLocationOn){
            debugLocationButton.color = Color.white;
            isDebugLocationOn = false;
        } 
        else{
            isDebugLocationOn = true;
            debugLocationButton.color = Color.green;
        } 
    }
}
