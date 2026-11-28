using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEditor;
using System;
using XCharts.Runtime;
using System.Globalization;


public class UpdateGraphs : MonoBehaviour
{
    public ReceiveDataScript server;

    public LineChart temperatureGraph; 
    public LineChart humidityGraph;
    public LineChart OzoneGraph;
    public LineChart covGraph;
    public LineChart pressureGraph;
    public LineChart UVGraph;


    //Graph setttings
    YAxis temperatureGraphSettings;
    YAxis OzoneGraphSettings;
    YAxis CovGraphSettings;
    YAxis PresureGraphSettings;
    YAxis UVGraphSettings;

    float temperature;
    float humidity;
    float pressure;
    float uv;
    float cov;
    float ozone;

    public TMP_Text debugText;
    private CultureInfo culture = new CultureInfo("es-ES");
    

    void Start()
    {
        temperatureGraphSettings = temperatureGraph.EnsureChartComponent<YAxis>();
        OzoneGraphSettings = OzoneGraph.EnsureChartComponent<YAxis>();
        CovGraphSettings = covGraph.EnsureChartComponent<YAxis>();
        PresureGraphSettings = pressureGraph.EnsureChartComponent<YAxis>();
        UVGraphSettings = UVGraph.EnsureChartComponent<YAxis>();

        InvokeRepeating("UpdateClock", 0, 1);
    }

    private void UpdateClock(){
        try{
            temperature = float.Parse(server.data.Split('%')[2], NumberStyles.Float, culture);
            humidity = float.Parse(server.data.Split('%')[3], NumberStyles.Float, culture);
            ozone = float.Parse(server.data.Split('%')[4], NumberStyles.Float, culture);
            cov = float.Parse(server.data.Split('%')[5], NumberStyles.Float, culture);
            pressure = float.Parse(server.data.Split('%')[6], NumberStyles.Float, culture);
            uv = float.Parse(server.data.Split('%')[7], NumberStyles.Float, culture);
           

            //debugText.text = temperature + ", " + humidity + ", " + ozone + ", " + cov + ", " + pressure + ", " + uv;
        }
        catch(Exception){
            temperature = 0;
            humidity = 0;
            ozone = 0;
            cov = 0;
            pressure = 0;
            uv = 0;
        }
        
        
        //Update graphs

        //temperature
        temperatureGraph.AddData(0, Math.Round(temperature, 2));

        if(((int)temperature) > temperatureGraphSettings.max){

            temperatureGraphSettings.max = (((int)(((int)temperature) / 10)) * 10) + 10;
            temperatureGraphSettings.interval = SetInterval(Mathf.Abs((float)temperatureGraphSettings.max) + Mathf.Abs((float)temperatureGraphSettings.min));
            Debug.Log("Total: " + (Mathf.Abs((float)temperatureGraphSettings.max) + Mathf.Abs((float)temperatureGraphSettings.min)));
        } 

        if(((int)temperature) < temperatureGraphSettings.min){
            temperatureGraphSettings.min = (((int)(((int)temperature) / 10)) * 10) - 10;
            temperatureGraphSettings.interval = SetInterval(Mathf.Abs((float)temperatureGraphSettings.max) + Mathf.Abs((float)temperatureGraphSettings.min));
        } 
    

        //Humidity
        humidityGraph.AddData(0, Math.Round(humidity, 2));
    
        //Ozone
        OzoneGraph.AddData(0, Math.Round(ozone, 2));

        if(((int)ozone) > OzoneGraphSettings.max){

            OzoneGraphSettings.max = (((int)(((int)ozone) / 10)) * 10) + 10;
            OzoneGraphSettings.interval = SetInterval(Mathf.Abs((float)OzoneGraphSettings.max) + Mathf.Abs((float)OzoneGraphSettings.min));
            Debug.Log("Total: " + (Mathf.Abs((float)OzoneGraphSettings.max) + Mathf.Abs((float)OzoneGraphSettings.min)));
        } 
    

        //COV
        covGraph.AddData(0, Math.Round(cov, 2));

        if(((int)cov) > CovGraphSettings.max){

            CovGraphSettings.max = (((int)(((int)cov) / 10)) * 10) + 10;
            CovGraphSettings.interval = SetInterval(Mathf.Abs((float)CovGraphSettings.max) + Mathf.Abs((float)CovGraphSettings.min));
            Debug.Log("Total: " + (Mathf.Abs((float)CovGraphSettings.max) + Mathf.Abs((float)CovGraphSettings.min)));
        } 
    

        //Pressure
        pressureGraph.AddData(0, Math.Round(pressure, 2));

        if(((int)pressure) > PresureGraphSettings.max){

            PresureGraphSettings.max = (((int)(((int)pressure) / 10)) * 10) + 10;
            PresureGraphSettings.interval = SetInterval(Mathf.Abs((float)PresureGraphSettings.max) + Mathf.Abs((float)PresureGraphSettings.min));
            Debug.Log("Total: " + (Mathf.Abs((float)PresureGraphSettings.max) + Mathf.Abs((float)PresureGraphSettings.min)));
        } 
    

        //UV
        UVGraph.AddData(0, Math.Round(uv, 2));

        if(((int)uv) > UVGraphSettings.max){

            UVGraphSettings.max = (((int)(((int)uv) / 10)) * 10) + 10;
            UVGraphSettings.interval = SetInterval(Mathf.Abs((float)UVGraphSettings.max) + Mathf.Abs((float)UVGraphSettings.min));
            Debug.Log("Total: " + (Mathf.Abs((float)UVGraphSettings.max) + Mathf.Abs((float)UVGraphSettings.min)));
        } 
        
    
    }

    private float SetInterval(float num){
        float newNum = 0;
        float formatedNum = 0;

        if(num > 1000){
            formatedNum = (Mathf.Floor(num / 100) / 10) - Mathf.Floor(Mathf.Floor(num / 100) / 10);

            if(formatedNum == 0.1f) newNum = Mathf.Floor(num / 100) / 10 + 0.4f;
            if(formatedNum == 0.2f) newNum = Mathf.Floor(num / 100) / 10 + 0.3f;
            if(formatedNum == 0.3f) newNum = Mathf.Floor(num / 100) / 10 + 0.2f;
            if(formatedNum == 0.4f) newNum = Mathf.Floor(num / 100) / 10 + 0.1f;
            if(formatedNum == 0.5f) newNum = Mathf.Floor(num / 100) / 10 + 0f;
            if(formatedNum == 0.6f) newNum = Mathf.Floor(num / 100) / 10 + 0.4f;
            if(formatedNum == 0.7f) newNum = Mathf.Floor(num / 100) / 10 + 0.3f;
            if(formatedNum == 0.8f) newNum = Mathf.Floor(num / 100) / 10 + 0.2f;
            if(formatedNum == 0.9f) newNum = Mathf.Floor(num / 100) / 10 + 0.1f;
            
            Debug.Log("Formated Num: " + formatedNum);
            Debug.Log("Num / 100: " + num / 100);
            Debug.Log("Interval: " + newNum * 10);

            return newNum * 100;
        }

        else{

            if(num % 100 == 0){
                newNum = num / 10;
                Debug.Log("Interval: " + newNum);
                return newNum;
            }
            else{
                formatedNum = num / 100 - Mathf.Floor(num / 100);

                if(formatedNum == 0.1f) newNum = num / 100 + 0.4f;
                if(formatedNum == 0.2f) newNum = num / 100 + 0.3f;
                if(formatedNum == 0.3f) newNum = num / 100 + 0.2f;
                if(formatedNum == 0.4f) newNum = num / 100 + 0.1f;
                if(formatedNum == 0.5f) newNum = num / 100 + 0f;
                if(formatedNum == 0.6f) newNum = num / 100 + 0.4f;
                if(formatedNum == 0.7f) newNum = num / 100 + 0.3f;
                if(formatedNum == 0.8f) newNum = num / 100 + 0.2f;
                if(formatedNum == 0.9f) newNum = num / 100 + 0.1f;
            
                Debug.Log("Formated Num: " + formatedNum);
                Debug.Log("Num / 100: " + num / 100);
                Debug.Log("Interval: " + newNum * 10);

                return newNum * 10;
            }
        }
    }
}
