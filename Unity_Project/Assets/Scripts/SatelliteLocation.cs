using System;
using System.Collections;
using System.Collections.Generic;
using Mapbox.Unity.Map;
using Microsoft.Geospatial;
using Microsoft.Maps.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Globalization;

public class SatelliteLocation : MonoBehaviour
{
    public MapRenderer map;
    [NonSerialized] public double lon;
    [NonSerialized] public double lat;
    private float elapsedTime = 0;
    private LatLon previousLatLon;
    private LatLon currentLatLon;
    private bool isSatLocButtonPressed = false;
    public Image debugLocationButton;
    public Slider debugLonSlider;
    public Slider debugLatSlider;
    public ReceiveDataScript server;
    public TMP_Text debugText;
    public AbstractMap newMap;
    private CultureInfo culture = new CultureInfo("es-ES");

    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("UpdateLocation", 0.2f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        if(previousLatLon != currentLatLon){
            elapsedTime += Time.deltaTime;
            lat = Vector2.Lerp(new Vector2((float)previousLatLon.LongitudeInDegrees, (float)previousLatLon.LatitudeInDegrees), new Vector2((float)currentLatLon.LongitudeInDegrees, (float)currentLatLon.LatitudeInDegrees), elapsedTime / 0.9f).y;
            lon = Vector2.Lerp(new Vector2((float)previousLatLon.LongitudeInDegrees, (float)previousLatLon.LatitudeInDegrees), new Vector2((float)currentLatLon.LongitudeInDegrees, (float)currentLatLon.LatitudeInDegrees), elapsedTime / 0.9f).x;
        }
        //transform.position = new Vector3(map.TransformLatLonAltToWorldPoint(new LatLonAlt(lat, lon, -6.81)).x, map.TransformLatLonAltToWorldPoint(new LatLonAlt(lat, lon, -6.81)).y, -6);
        transform.position = new Vector3(newMap.GeoToWorldPosition(new Mapbox.Utils.Vector2d(lat, lon)).x, 20, newMap.GeoToWorldPosition(new Mapbox.Utils.Vector2d(lat, lon)).z);
        Debug.Log(newMap.GeoToWorldPosition(new Mapbox.Utils.Vector2d(lat, lon)));
    }

    private void UpdateLocation(){

        if(isSatLocButtonPressed){
            lat = debugLatSlider.value;
            lon = debugLonSlider.value;   
        }
        else{
            try{
                lat = double.Parse(server.data.Split('%')[0], NumberStyles.Float, culture);
                lon = double.Parse(server.data.Split('%')[1], NumberStyles.Float, culture);
                Debug.Log("Lat: " + lat + " Lon:" +  lon);
                debugText.text = "Lat: " + lat  + " Lon:" +  lon +"\n data: " + server.data;
            }
            catch(Exception){
                lat = 0;
                lon = 0;
            }
            
        }
        
        
        previousLatLon = currentLatLon;
        currentLatLon = new LatLon(lat, lon);
        elapsedTime = 0;
    }

    public void OnPressSatLocationButton(){
        if(!isSatLocButtonPressed){
            isSatLocButtonPressed = true;
            debugLocationButton.color = Color.green;
        } 
        else{
            isSatLocButtonPressed = false;
            debugLocationButton.color = Color.white;
        } 
    }
}
