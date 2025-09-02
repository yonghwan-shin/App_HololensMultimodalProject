using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Events;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit;
using UnityEngine.UI;
using Unity.VisualScripting;

public class TargetBehaviour : MonoBehaviour
//, IMixedRealityFocusHandler
//, IMixedRealityGestureHandler
{
    public Image indicator;
    const float MAX_DWELL_TIME = 1.0f;
    private static Color DEFAULT_COLOUR = Color.grey;
    private static Color SUCCESS_COLOUR = Color.green;
    private static Color TARGET_COLOUR = Color.red;
    //public UnityEvent onDwellEnd;
    public enum DWELL_EVENT_TYPE { OFF, ON };
    public enum TARGET_TYPE { BUTTON, TARGET, PLANE, NONE, OBSTACLE };
    //public enum SELECTION_TYPE { DWELL, CLICK };
    public DWELL_EVENT_TYPE current_dwell_status;
    public TARGET_TYPE current_target_type;
    //public SELECTION_TYPE current_selection_type;
    public StudyDesign.Study.SelectionType current_selection_type;
    public bool isClicked = false;
    public float currentDwellTime;

    public UnityEvent dwellStartEvent;
    public UnityEvent dwellEndEvent;
    public UnityEvent dwellSuccessEvent;
    public UnityEvent ClickEvent;

    public Material material;
    public float current_score;
    public float prev_score = 0f;
    public float contribute_score = 0f;
    //public float CS = 0.87f; // stickiness
    public float CS = 0.70f; // stickiness
    //public float CG = 0.13f; // snappines
    public float CG = 0.30f; // snappiness

    // Start is called before the first frame update

    void Start()
    {
        //ResetTarget(_TARGET_TYPE: TARGET_TYPE.TARGET);
        material = GetComponent<Renderer>().material;
        //ResetTarget();
        dwellStartEvent.AddListener(() =>
        {
            UpdateDwellStatus(DWELL_EVENT_TYPE.ON);
            isClicked = false;
        });

        dwellEndEvent.AddListener(() =>
        {
            try
            {
                indicator.fillAmount = 0f;
            }
            catch
            {

            }
            UpdateDwellStatus(DWELL_EVENT_TYPE.OFF);
            ResetTime();
            isClicked = false;
        });

        dwellSuccessEvent.AddListener(() =>
        {
            //when there is a successful dwell -> do next trial
            ResetTime();
            isClicked = false;
            Debug.Log("dwellSuccess! from " + this.transform.name);
            if (current_target_type == TARGET_TYPE.BUTTON) // if it is centre button
            {
                if (GameManager.instance.current_scene == GameManager.SCENE.PREP)
                {
                    GameManager.instance.SceneChange(GameManager.SCENE.BEFORE_TRIAL);
                }
                else if (GameManager.instance.current_scene == GameManager.SCENE.BEFORE_TRIAL)
                {
                    GameManager.instance.SceneChange(GameManager.SCENE.TRIAL);
                }
            }
            else // normal target
            {
                //go to next step

                GameManager.instance.study.fittsLaw.nextStep(success: true);
                //make success sound

            }

        });
        ClickEvent.AddListener(() =>
        {
            ResetTime();
            isClicked = false;
            Debug.Log("clicked from " + transform.name);
            if (current_target_type == TARGET_TYPE.BUTTON)
            {
                if (GameManager.instance.current_scene == GameManager.SCENE.PREP)
                {
                    GameManager.instance.SceneChange(GameManager.SCENE.BEFORE_TRIAL);
                }
                else if (GameManager.instance.current_scene == GameManager.SCENE.BEFORE_TRIAL)
                {
                    GameManager.instance.SceneChange(GameManager.SCENE.TRIAL);
                }
            }
            else if (current_target_type == TARGET_TYPE.TARGET)
            {
                if (GameManager.instance.current_scene == GameManager.SCENE.TRIAL)
                {
                    if (current_dwell_status == DWELL_EVENT_TYPE.ON)
                    {
                        GameManager.instance.study.fittsLaw.nextStep(success: true);
                    }
                    else
                    {
                        GameManager.instance.study.fittsLaw.nextStep(success: false);
                    }
                }
            }
        });

    }
    void Update()
    {
        if (GameManager.instance.study.currentSelection == StudyDesign.Study.SelectionType.Score && (current_target_type == TARGET_TYPE.TARGET || current_target_type == TARGET_TYPE.OBSTACLE) && !(current_target_type == TARGET_TYPE.BUTTON))
        {

            // scoring algorithm
            Ray ray;
            if (GameManager.instance.study.currentCursor == StudyDesign.Study.CursorType.MM)
            {
                ray = new Ray(GameManager.instance.head.position, GameManager.instance.mmcursor.multimodalCursorDirection);
            }
            else
            {
                ray = new Ray(GameManager.instance.head.position, GameManager.instance.mmcursor.headDirection);
            }
            float alpha = Vector3.Angle(ray.direction, transform.position - GameManager.instance.head.position);
            contribute_score = 1 - alpha / 6f;
            if (contribute_score < 0) contribute_score = 0f;
            current_score = prev_score * CS + contribute_score * CG;

            if (current_dwell_status == DWELL_EVENT_TYPE.ON && current_target_type != TARGET_TYPE.NONE && current_target_type != TARGET_TYPE.PLANE)
            {
                AddTime();
                GameManager.instance.study.fittsLaw.onGoing = true;
                //if (current_selection_type == SELECTION_TYPE.CLICK)
                ChangeColour(SUCCESS_COLOUR);
                //else
                //ChangeColour(Color.Lerp(TARGET_COLOUR, SUCCESS_COLOUR, currentDwellTime / MAX_DWELL_TIME));
                //if (current_selection_type == StudyDesign.Study.SelectionType.Dwell || current_target_type == TARGET_TYPE.BUTTON)
                {
                    indicator.fillAmount = currentDwellTime / MAX_DWELL_TIME;
                }

                if (CheckTime())    //Check the current dwell time exceeds the threshold
                {
                    dwellSuccessEvent.Invoke();
                }
            }
            else
            {
                GameManager.instance.study.fittsLaw.onGoing = false;
                ChangeColour(current_target_type);
                try
                {
                    indicator.fillAmount = 0f;

                }
                catch
                {

                }
            }

            prev_score = current_score;


        }
        else if (GameManager.instance.study.currentSelection == StudyDesign.Study.SelectionType.Dwell || current_target_type == TARGET_TYPE.BUTTON)
        {
            if (current_dwell_status == DWELL_EVENT_TYPE.ON && current_target_type != TARGET_TYPE.NONE && current_target_type != TARGET_TYPE.PLANE)
            {
                AddTime();
                GameManager.instance.study.fittsLaw.onGoing = true;
                //if (current_selection_type == SELECTION_TYPE.CLICK)
                ChangeColour(SUCCESS_COLOUR);
                //else
                //ChangeColour(Color.Lerp(TARGET_COLOUR, SUCCESS_COLOUR, currentDwellTime / MAX_DWELL_TIME));
                if (current_selection_type == StudyDesign.Study.SelectionType.Dwell || current_target_type == TARGET_TYPE.BUTTON)
                {
                    indicator.fillAmount = currentDwellTime / MAX_DWELL_TIME;
                }

                if (CheckTime() && (current_selection_type == StudyDesign.Study.SelectionType.Dwell || current_target_type == TARGET_TYPE.BUTTON))    //Check the current dwell time exceeds the threshold
                {
                    dwellSuccessEvent.Invoke();
                }
                //else if (current_selection_type == StudyDesign.Study.SelectionType.Click)
                //{
                //    //check air tap
                //    if (!GameManager.instance.Tapped)
                //    {
                //        dwellSuccessEvent.Invoke();
                //    }
                //}
            }
            else
            {
                GameManager.instance.study.fittsLaw.onGoing = false;
                ChangeColour(current_target_type);
                try
                {
                    indicator.fillAmount = 0f;
                }
                catch
                {

                }
            }

        }
        else
        {
            GameManager.instance.study.fittsLaw.onGoing = false;
            ChangeColour(current_target_type);
            try
            {
                indicator.fillAmount = 0f;
            }
            catch
            {

            }
        }


        // only in 'ongoing' process


    }

    public void MakeCurrentTarget()
    {
        current_target_type = TARGET_TYPE.TARGET;
        prev_score = 0f;
        current_score = 0f;
    }
    public void UnMakeCurrentTarget()
    {
        current_target_type = TARGET_TYPE.NONE;
        prev_score = 0f;
        current_score = 0f;
    }
    public void MakeButton()
    {
        current_target_type = TARGET_TYPE.BUTTON;
    }
    public void MakeObstacle()
    {
        current_target_type = TARGET_TYPE.OBSTACLE; prev_score = 0f; current_score = 0f;
    }
    public void CheckTap()
    {
        if (current_selection_type == StudyDesign.Study.SelectionType.Click)
        {
            if (current_target_type == TARGET_TYPE.TARGET)
            {
                ClickEvent.Invoke();
            }
            else if (current_target_type == TARGET_TYPE.BUTTON)
            {
                if (current_dwell_status == DWELL_EVENT_TYPE.ON)
                {
                    ClickEvent.Invoke();
                }
            }
        }

    }
    public void OnEnable()
    {
        //CoreServices.InputSystem?.RegisterHandler<IMixedRealityGestureHandler>(this);
        //ResetTarget();
    }
    public void OnDisable()
    {
        //ResetTarget();
        dwellEndEvent.Invoke();
        //CoreServices.InputSystem?.UnregisterHandler<IMixedRealityGestureHandler>(this);
    }

    public void AddTime()
    {
        currentDwellTime += Time.deltaTime;
    }
    public void ResetTarget(
        DWELL_EVENT_TYPE _EVENT_TYPE = DWELL_EVENT_TYPE.OFF,
        TARGET_TYPE _TARGET_TYPE = TARGET_TYPE.NONE,
        StudyDesign.Study.SelectionType _SELECTION_TYPE = StudyDesign.Study.SelectionType.Dwell)
    {
        ResetTime();
        current_dwell_status = _EVENT_TYPE;
        current_target_type = (current_target_type != TARGET_TYPE.PLANE) ? _TARGET_TYPE : TARGET_TYPE.PLANE;
        current_selection_type = _SELECTION_TYPE;
        //thisRend = GetComponent<Renderer>();

        ChangeColour(current_target_type);
    }
    private void ResetTime()
    {
        currentDwellTime = 0f;
    }
    private void ChangeColour(Color c)
    {

        if ((current_target_type != TARGET_TYPE.PLANE))
        {
            //thisRend.material.SetColor("_Color", c);
            material.color = c;

        }
        else
        {
            //thisRend.material.SetColor("_Color", Color.clear);
            material.color = Color.clear;
        }

    }
    private void ChangeColour(TARGET_TYPE _TARGET_TYPE)
    {

        switch (_TARGET_TYPE)
        {
            case TARGET_TYPE.BUTTON:
                ChangeColour(TARGET_COLOUR);
                break;
            case TARGET_TYPE.TARGET:
                ChangeColour(TARGET_COLOUR);
                break;
            case TARGET_TYPE.NONE:
                ChangeColour(DEFAULT_COLOUR);
                break;
            case TARGET_TYPE.PLANE:
                ChangeColour(Color.clear);
                break;
        }
    }
    private bool CheckTime()
    {
        bool result = currentDwellTime >= MAX_DWELL_TIME ? true : false;
        return result;
    }
    public void dwellEnd()
    {
        Debug.Log(this.transform.name + " dwell end");

        //onDwellEnd.Invoke();
    }
    public void SetSelectionMethod(StudyDesign.Study.SelectionType type)
    {
        current_selection_type = type;
    }


    public void UpdateDwellStatus(DWELL_EVENT_TYPE type)
    {
        current_dwell_status = type;
        //Debug.Log(type.ToString());
    }

    //public void OnFocusEnter(FocusEventData eventData)
    //{
    //    dwellStartEvent.Invoke();
    //    //throw new NotImplementedException();
    //}

    //public void OnFocusExit(FocusEventData eventData)
    //{
    //    dwellEndEvent.Invoke();
    //}

    //public void OnInputUp(InputEventData eventData)
    //{
    //    isClicked = true;
    //    Debug.Log("UP");
    //    //CheckTap();
    //}

    //public void OnInputDown(InputEventData eventData)
    //{
    //    isClicked = false;
    //}

    //public void OnPointerDown(MixedRealityPointerEventData eventData)
    //{
    //    //throw new NotImplementedException();
    //    //Debug.Log("Down" + eventData.ToString());
    //    //CheckTap();
    //}

    //public void OnPointerDragged(MixedRealityPointerEventData eventData)
    //{
    //    //throw new NotImplementedException();
    //}

    //public void OnPointerUp(MixedRealityPointerEventData eventData)
    //{
    //    //throw new NotImplementedException();
    //}

    //public void OnPointerClicked(MixedRealityPointerEventData eventData)
    //{
    //    //throw new NotImplementedException();
    //    //Debug.Log("Clicked" + eventData.ToString());
    //}
    //public void OnGestureStarted(InputEventData eventData)
    //{
    //    //Debug.Log("Gesture started: " + eventData.MixedRealityInputAction.Description);

    //}

    //public void OnGestureUpdated(InputEventData eventData)
    //{
    //}

    //public void OnGestureCompleted(InputEventData eventData)
    //{

    //    if (eventData.MixedRealityInputAction.Description.ToString() == "Select")
    //    {
    //        Debug.Log("Gesture completed: " + eventData.MixedRealityInputAction.Description + eventData.MixedRealityInputAction.GetType() + " " + eventData.MixedRealityInputAction.ToString());
    //        GameManager.instance.debugText.text = "CLICK";
    //        CheckTap();
    //    }
    //}

    //public void OnGestureCanceled(InputEventData eventData)
    //{
    //}
}

