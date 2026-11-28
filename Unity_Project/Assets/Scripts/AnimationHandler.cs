using System;
using System.Collections;
using System.Collections.Generic;
using Mapbox.Unity.Map;
using UnityEngine;

public class AnimationHandler : MonoBehaviour
{
    public AbstractMap abstractMap;
    public void AnimationEventMehtod(){
        abstractMap.UpdateMap(22f);
    }
}
