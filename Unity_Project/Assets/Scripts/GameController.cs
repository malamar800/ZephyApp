using System.Collections;
using System.Collections.Generic;
using Mapbox.Unity.Map;
using Microsoft.Geospatial;
using Microsoft.Maps.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public Animator findButtonAnim;
    public Animator soundButtonAnim;
    public RawImage locationButton;
    public RawImage satelliteButton;
    public Texture2D locationButtonUnpressed;
    public Texture2D locationButtonPressed;
    public Texture2D satelliteButtonUnpressed;
    public Texture2D satelliteButtonPressed;
    public GameObject conectionMenu;
    public GameObject invisibleButton;
    public GameObject satellite;
    public Sprite roundLocation;
    public Sprite squaredLocation;
    public MoveMap moveMapScript;
    private SpriteRenderer satelliteImage;
    public GameObject findMenu;
    private Animator findMenuAnim;
    private float compassValue;
    public GameObject arrow;
    public GameObject user;
    public TMP_Text distanceText;
    public MapRenderer map;
    public SatelliteLocation satelliteLocationScript;
    public UserLocation userLocationScript;
    private bool isKButtonClicked;
    public Image kButton;
    public TMP_Text aheadText;
    public AbstractMap abstractMap;
    public AnimationHandler animationHandlerScript;
    private float lastZoom;
    public TMP_Text soundSubHeading;
    
    // Start is called before the first frame update
    void Start()
    {
        satelliteImage = satellite.GetComponent<SpriteRenderer>();
        findMenuAnim = findMenu.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(findMenu.activeSelf){
            float degreesToAdd;
            Vector3 direction;
            float distance;
            LatLon userPos = new LatLon(userLocationScript.lat, userLocationScript.lon);
            LatLon satellitePos = new LatLon(satelliteLocationScript.lat, satelliteLocationScript.lon);
            
            Input.compass.enabled = true;
            compassValue = Input.compass.magneticHeading;
            direction = new Vector3(satellite.transform.position.x*1000 - user.transform.position.x*1000, 0, satellite.transform.position.z*1000 - user.transform.position.z*1000).normalized;
            degreesToAdd = Mathf.Acos(((direction.x * Vector3.forward.x) + (direction.z * Vector3.forward.z))/(Mathf.Sqrt(Mathf.Pow(direction.x, 2) + Mathf.Pow(direction.z, 2)) * Mathf.Sqrt(Mathf.Pow(Vector3.forward.x, 2) + Mathf.Pow(Vector3.forward.z, 2)))) * (180/Mathf.PI);
            
            if(direction.x > 0) arrow.transform.eulerAngles = new Vector3(0, 0, Mathf.Round(-compassValue)) - new Vector3(0,0, Mathf.Round(-compassValue)*2) - new Vector3(0,0, degreesToAdd);
            else arrow.transform.eulerAngles = new Vector3(0, 0, Mathf.Round(-compassValue)) - new Vector3(0,0, Mathf.Round(-compassValue)*2) + new Vector3(0,0, degreesToAdd);
            
            if(!isKButtonClicked) distance = 2 * 6371 * Mathf.Asin(Mathf.Sqrt(Mathf.Pow(Mathf.Sin(((float)(satellitePos.LatitudeInRadians - userPos.LatitudeInRadians))/2), 2) + Mathf.Cos((float)userPos.LatitudeInRadians) * Mathf.Cos((float)satellitePos.LatitudeInRadians) * Mathf.Pow(Mathf.Sin(((float)(satellitePos.LongitudeInRadians - userPos.LongitudeInRadians))/2), 2)));
            else distance = 0.005f;

            if(distance < 1) distanceText.text = Mathf.Round(distance * 1000) + " m";
            else  distanceText.text = Mathf.Round(distance * 100) / 100 + " km";

            if(Mathf.Round(distance * 1000) < 10){
                findMenuAnim.SetBool("isUserNear", true);
                aheadText.text = "cerca";
            } 
            else{
                findMenuAnim.SetBool("isUserNear", false);
                aheadText.text = "adelante";
            } 

            Debug.Log("distance: " + distance + " userPos: " + userPos + " satellitePos: " +satellitePos);
            
        }

        invisibleButton.transform.position = Camera.main.WorldToScreenPoint(satellite.transform.position);
        if(moveMapScript.panelNeedsToHidde) satelliteImage.sprite = roundLocation;
    }

    public void onFindButtonPress(){
        findButtonAnim.SetBool("onButtonPressed", true);
        moveMapScript.panelNeedsToHidde = true;
        findMenu.SetActive(true);
        findMenuAnim.SetBool("isFundButtonPressed", true);
        moveMapScript.isGrabberSelected = true;
        lastZoom = abstractMap.Zoom;
    }

    public void onSoundButtonPress(){
        soundButtonAnim.SetBool("onButtonPressed", true);
        if(soundSubHeading.text == "Apagado") soundSubHeading.text = "Encendido";
        else soundSubHeading.text = "Apagado";
    }

    public void onLocationButtonPress(){
        locationButton.texture = locationButtonPressed;
        satelliteButton.texture = satelliteButtonUnpressed;
        conectionMenu.SetActive(false);
    }

    public void onSatelliteButtonPress(){
        locationButton.texture = locationButtonUnpressed;
        satelliteButton.texture = satelliteButtonPressed;
        conectionMenu.SetActive(true);

    }

    public void OnClickInvisibleSatButton(){
       if(moveMapScript.panelTransform.anchoredPosition.y == -2500) moveMapScript.panelNeedsToAppear = true;
        satelliteImage.sprite = squaredLocation;  
    }

    public void OnClickExitFindMenuButton(){
        findMenuAnim.SetBool("isFundButtonPressed", false);
        findMenu.SetActive(false);
        satelliteImage.sprite = squaredLocation;
        moveMapScript.panelNeedsToAppear = true;
        moveMapScript.isGrabberSelected = false;
        abstractMap.UpdateMap(lastZoom);
    }

    public void OnClickKButtonButton(){
        if(isKButtonClicked){
            isKButtonClicked = false;
            kButton.color = Color.white;
        }
        else{
            isKButtonClicked = true;
            kButton.color = Color.green;
        }
    }
}
