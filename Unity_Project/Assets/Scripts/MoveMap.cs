using System;
using System.Collections;
using System.Collections.Generic;
using Mapbox.Unity.Map;
using Microsoft.Geospatial;
using Microsoft.Maps.Unity;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XCharts.Runtime;

public class MoveMap : MonoBehaviour
{
    private int loopCount = 0;
    public float mapZoomSensibility;
    //public float mapZoomSensibilityMultiplier;
    [NonSerialized] public bool isGrabberSelected = false;
    private bool isPickPointInstantiated = false;
    public GameObject panel;
    public Image mapButton;
    public Image satelliteButton;
    private MapRenderer mapRenderer;
    private DefaultTextureTileLayer defaultTextureTileLayer;
    private List<float> previousDistances = new List<float>();
    public GameObject pickPointPrefab;
    private GameObject pickPoint;
    public GameObject debugText;
    [NonSerialized] public bool panelNeedsToHidde;
    [NonSerialized] public bool panelNeedsToAppear;
    [NonSerialized] public RectTransform panelTransform;
    public Animator panelAnim;
    private float elapsedTime;
    public GameObject satellite;
    public GameObject connectionPanel;
    public GameObject mainCam;
    private Camera camComponent;
    private AbstractMap abstractMapComponent;
    public GameObject abstractMap;
    private Vector3 initialPos = new Vector3(0,0,0);
    private int divider = 32;
    
    void Start()
    {
        mapRenderer = GetComponent<MapRenderer>();
        defaultTextureTileLayer = GetComponent<DefaultTextureTileLayer>();
        panelTransform = panel.GetComponent<RectTransform>();
        camComponent = mainCam.GetComponent<Camera>();
        abstractMapComponent = abstractMap.GetComponent<AbstractMap>();
        Application.targetFrameRate = 120;
    }

    
    void Update()
    {
        if(panelNeedsToHidde){
            elapsedTime += Time.deltaTime;
            satellite.transform.localScale = Vector3.Lerp(new Vector3(14.65f, 14.65f,14.65f), new Vector3(12.72067f, 12.72067f,12.72067f), elapsedTime/0.15f);
            if(elapsedTime/0.15f < 1) panel.transform.Translate(Vector3.down * Time.deltaTime * 10000);
            else{
                elapsedTime = 0;
                panelTransform.anchoredPosition = new Vector2(panelTransform.anchoredPosition.x, -2500);
                panelNeedsToHidde = false;
            } 
        }

        if(panelNeedsToAppear){
            elapsedTime += Time.deltaTime;
            panelTransform.anchoredPosition = Vector3.Lerp(new Vector3(panelTransform.anchoredPosition.x, -2500,0), new Vector3(panelTransform.anchoredPosition.x, -950,0), elapsedTime/0.15f);
            satellite.transform.localScale = Vector3.Lerp(new Vector3(12.72067f, 12.72067f,12.72067f), new Vector3(14.65f, 14.65f,14.65f), elapsedTime/0.15f);
            if(elapsedTime/0.15f >= 1){
                elapsedTime = 0;
                panelNeedsToAppear = false;
            } 
            
            
        }
        
        if (Input.GetKey(KeyCode.Escape)) panelNeedsToHidde = true;
           
        if(Input.touchCount == 0){ 
            loopCount = 0; //Reset loop count
            previousDistances.Clear(); //Clear distances array

            abstractMap.transform.parent = null;  
            Destroy(GameObject.Find("pickPoint(Clone)")); //Destroy Pick-Point
            isPickPointInstantiated = false;
        }

        if(Input.touchCount == 1 && !isGrabberSelected && connectionPanel.activeSelf == false){ //Pan
            Touch touch = Input.GetTouch(0);

            if(!isPickPointInstantiated){
                pickPoint = Instantiate(pickPointPrefab, new Vector3(Camera.main.ScreenToWorldPoint(touch.position).x, 100, Camera.main.ScreenToWorldPoint(touch.position).z), new quaternion(0,0,0,0)); 
                abstractMap.transform.parent = pickPoint.transform; //Instantiate and assign a Pick-Point as a parent of the map GameObject
                isPickPointInstantiated = true;
            }
            pickPoint.transform.position = new Vector3(Camera.main.ScreenToWorldPoint(touch.position).x, 100, Camera.main.ScreenToWorldPoint(touch.position).z); //Moves the Pick-Point to finguer's position
            abstractMapComponent.UpdateMap(abstractMapComponent.WorldToGeoPosition(Camera.main.transform.position), abstractMapComponent.Zoom); //Set map center point to camera's position
            abstractMap.transform.position = new Vector3(0, 0, 0); //Center the map to x=0 and y=0
            
            /*if(!isPickPointInstantiated){
                initialPos = new Vector3(Camera.main.ScreenToWorldPoint(touch.position).x, 100, Camera.main.ScreenToWorldPoint(touch.position).z);
                pickPoint = Instantiate(pickPointPrefab, initialPos, new quaternion(0,0,0,0)); //Creates a pick point in finguer's position
                isPickPointInstantiated = true;
            }
            //mainCam.transform.position -= new Vector3(pickPoint.transform.position.x - initialPos.x, pickPoint.transform.position.y - initialPos.y, 0); //Moves the camera in the oppossite direction
            abstractMapComponent.UpdateMap(abstractMapComponent.CenterLatitudeLongitude - new Mapbox.Utils.Vector2d(abstractMapComponent.WorldToGeoPosition(pickPoint.transform.position).x - abstractMapComponent.WorldToGeoPosition(initialPos).x, abstractMapComponent.WorldToGeoPosition(pickPoint.transform.position).y - abstractMapComponent.WorldToGeoPosition(initialPos).y));
            pickPoint.transform.position = new Vector3(Camera.main.ScreenToWorldPoint(touch.position).x, 100, Camera.main.ScreenToWorldPoint(touch.position).z); //Moves the Pick-Point to finguer's position
            //abstractMapComponent.SetZoom(abstractMapComponent.AbsoluteZoom);
            Debug.Log("Finguer pos: " + Camera.main.ScreenToWorldPoint(touch.position).x + " " + Camera.main.ScreenToWorldPoint(touch.position).z);*/
        }

        if(Input.touchCount == 2){ //Zoom
            abstractMap.transform.parent = null;
            Destroy(GameObject.Find("pickPoint(Clone)")); //Destroy any Pick-Points
            isPickPointInstantiated = false;

            /*Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);
            
            float currentDistance = Mathf.Sqrt(Mathf.Pow(touch2.position.x - touch1.position.x, 2) + math.pow(touch2.position.y - touch1.position.y, 2)); //calculate distance between points using pythagoras theorem
            previousDistances.Add(currentDistance); //Add calculated distance to the array

            try{
                mapZoomSensibility = Mathf.Abs(currentDistance - previousDistances[loopCount - 1]); //Set zoom sensibility depending on distance between finguers

                if(previousDistances[loopCount - 1] > currentDistance){
                    camComponent.orthographicSize += camComponent.orthographicSize / divider * mapZoomSensibility * Time.deltaTime; //Zoom-in
                }
                if(previousDistances[loopCount - 1] < currentDistance){
                    camComponent.orthographicSize -= camComponent.orthographicSize / divider * mapZoomSensibility * Time.deltaTime; //Zoom-out
                }
            }
            catch(ArgumentOutOfRangeException){
                //Nothing over here
            }
            
            if(previousDistances.ToArray().Length > 20){
                previousDistances.RemoveRange(0,15);
                loopCount -= 15;
            }
            loopCount++;*/
        }
    }


    /*Button Functions*/
    public void onPressMapButton(){
        abstractMapComponent.ImageLayer.SetLayerSource(ImagerySourceType.MapboxStreets);

        mapButton.color = new Color(0.0f, 0.6172194f, 1f, 1f);
        satelliteButton.color = Color.white;
    }

    public void onPressSatelliteButton(){
        abstractMapComponent.ImageLayer.SetLayerSource(ImagerySourceType.MapboxSatelliteStreet);

        satelliteButton.color = new Color(0.0f, 0.6172194f, 1f, 1f);
        mapButton.color = Color.white;
    }

    public void OnClickGrabber(){
        Touch grabberTouch = Input.touches[0];
        
        if(panelTransform.anchoredPosition.y > -943){
            if(grabberTouch.deltaPosition.y < 0 &&  grabberTouch.position.y < panel.transform.position.y) panel.transform.position += new Vector3(0, grabberTouch.deltaPosition.y, 0);
        }
        else panel.transform.position += new Vector3(0, grabberTouch.deltaPosition.y, 0);
        
        
    }

    public void OnSelectGrabber(){
        isGrabberSelected = true;
        abstractMap.transform.parent = null;
        Destroy(GameObject.Find("pickPoint(Clone)")); //Destroy any Pick-Points
        isPickPointInstantiated = false;
    }

    public void OnDeselectGrabber(){
        isGrabberSelected = false;
        if(panelTransform.anchoredPosition.y < -1500){
            panelNeedsToHidde = true;
        }
    }

    public void OnPressDButton(){
        if(debugText.activeInHierarchy) debugText.SetActive(false);
        else debugText.SetActive(true);
    }

    public void OnPressPButton(){
        panelNeedsToAppear = true;
    }
}
