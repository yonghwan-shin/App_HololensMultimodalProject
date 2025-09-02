using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Input;
using UnityEngine.EventSystems;
using Microsoft.MixedReality.Toolkit.Utilities;
using Microsoft.MixedReality.OpenXR;
using Handedness = Microsoft.MixedReality.Toolkit.Utilities.Handedness;

public class AirTap : MonoBehaviour, IMixedRealityGestureHandler, IMixedRealityInputHandler
{
    private const float PinchThreshold = 0.7f;
    private const float GrabThreshold = 0.4f;
    private bool previousTap;
    private bool currentTap;
    private IMixedRealityHandJointService handJointService;
    public MixedRealityInputAction airTapInputAction;
    float lastClick = 0.0f;
    float THRESHOLD = 0.2f;
    
    public static bool IsPinching(Handedness trackedHand)
    {
        //if (handJointService != null)
        return HandPoseUtils.CalculateIndexPinch(trackedHand) > PinchThreshold;
    }
    private void Start()
    {
        
        handJointService = CoreServices.GetInputSystemDataProvider<IMixedRealityHandJointService>();
        previousTap = false;
        currentTap = true;
        //var recognizer = new Microsoft.MixedReality.OpenXR.GestureRecognizer();

        //Recognizer.Start();
        //GestureRecognizer.
        //GestureRecognizer.SetRecognizableGestures(GestureSettings.Tap | GestureSettings.DoubleTap);
        //GestureRecognizer.TappedEvent += (source, tapCount, ray) =>
        //{
        //    if (tapCount == 1)
        //        Invoke("SingleTap", DELAY);
        //    else if (tapCount == 2)
        //    {
        //        CancelInvoke("SingleTap");
        //        DoubleTap();
        //    }
        //};

    }
    void Update()
    {

    }
    void LateUpdate()
    {
        var handJointService = CoreServices.GetInputSystemDataProvider<IMixedRealityHandJointService>();
        if (handJointService != null)
        {
            if (handJointService.IsHandTracked(Handedness.Right))
            {
                if (IsPinching(Handedness.Right))
                {
                    if (currentTap == false)
                    {
                        //Debug.Log($"Tap detected [{Time.frameCount}]");
                        //GameManager.instance.debugText.text = "CLICK";
                    }
                    currentTap = true;
                    return;
                }
            }

        }
        //GameManager.instance.debugText.text = "";
        currentTap = false;
    }
    private void OnEnable()
    {
        CoreServices.InputSystem?.RegisterHandler<IMixedRealityGestureHandler>(this);
        //MixedRealityInputSystem..AddHandler<IMixedRealityInputHandler<MixedRealityInputAction>>(this);
    }
    private void OnDisable()
    {
        CoreServices.InputSystem?.UnregisterHandler<IMixedRealityGestureHandler>(this);
    }
    public void Tap()
    {

    }

    public void OnGestureStarted(InputEventData eventData)
    {
        Debug.Log("Gesture started: " + eventData.MixedRealityInputAction.Description);

    }

    public void OnGestureUpdated(InputEventData eventData)
    {
    }

    public void OnGestureCompleted(InputEventData eventData)
    {
        //Debug.Log("Gesture completed: " + eventData.MixedRealityInputAction.Description + eventData.MixedRealityInputAction.GetType() + " " + eventData.MixedRealityInputAction.ToString());
    }

    public void OnGestureCanceled(InputEventData eventData)
    {
        //GameManager.instance.debugText.text = eventData.MixedRealityInputAction.Description + "Canceled";
    }

    public void OnInputUp(InputEventData eventData)
    {
        //throw new System.NotImplementedException();


        //if (eventData.MixedRealityInputAction == MixedRealityInputAction.None)
        //{
        //    GameManager.instance.debugText.text = eventData.MixedRealityInputAction.Description + "None";
        //    return;
        //}
        //else
        //{

        //    GameManager.instance.debugText.text = eventData.MixedRealityInputAction.Description + "up";
        //}

    }


    public void OnInputDown(InputEventData eventData)
    {

        //GameManager.instance.debugText.text = eventData.MixedRealityInputAction.Description + "down";
        if (lastClick < Time.realtimeSinceStartup - THRESHOLD)
        {
            GameManager.instance.targetControl.sendTap();

        }
        lastClick = Time.realtimeSinceStartup;
        //throw new System.NotImplementedException();
    }
}
