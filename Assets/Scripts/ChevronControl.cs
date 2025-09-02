using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChevronControl : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.current_scene == GameManager.SCENE.TRIAL)
        {
            float position_ratio = 0.2f;
            if (GameManager.instance.study.fittsLaw.stepCount == 0)
            {
                position_ratio = 0.5f;
            }
            else
            {
                position_ratio = 0.2f;
            }
            //targetControl.getOneTarget(study.fittsLaw.endNum).position;
            transform.localPosition = Vector3.Lerp(
               GameManager.instance.targetControl.getOneTarget(GameManager.instance.study.fittsLaw.startNum).position,
               GameManager.instance.targetControl.getOneTarget(GameManager.instance.study.fittsLaw.endNum).position,
                position_ratio);
            //transform.rotation = Quaternion.LookRotation(TargetPosition.instance.targets.transform.GetChild(GameManager.instance.currentFittsLaw.endNum).transform.position - transform.position, transform.up);
            transform.LookAt(GameManager.instance.targetControl.getOneTarget(GameManager.instance.study.fittsLaw.startNum), Vector3.forward);
            //transform.LookAt(CameraCache.Main.transform.position, Vector3.up);
            //transform.rota
        }
    }
}
