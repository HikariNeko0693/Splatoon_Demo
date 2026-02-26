using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Cinemachine;

public class ShootingSystem : MonoBehaviour
{
    MovementInput input;
    [SerializeField] ParticleSystem inkParticle;
    [SerializeField] Transform parentController;
    [SerializeField] Transform splatGunNozzle;
    [SerializeField] CinemachineFreeLook freeLookCamera;
    CinemachineImpulseSource impulseSource;

    float baseXSpeed;
    float baseYSpeed;

    void Start()
    {
        input = GetComponent<MovementInput>();

        if (freeLookCamera != null)
        {
            impulseSource = freeLookCamera.GetComponent<CinemachineImpulseSource>();
            CameraSettings.Load();

            baseXSpeed = freeLookCamera.m_XAxis.m_MaxSpeed;
            baseYSpeed = freeLookCamera.m_YAxis.m_MaxSpeed;
        }
        else
        {
            Debug.LogError("freeLookCamera is null!");
        }
    }

    /* 原项目版本，由于需要加入输入锁遂进行修改
    void Update()
    {
        Vector3 angle = parentController.localEulerAngles;
        input.blockRotationPlayer = Input.GetMouseButton(0);
        bool pressing = Input.GetMouseButton(0);
        
        if (Input.GetMouseButton(0))
        {
            VisualPolish();
            input.RotateToCamera(transform);
        }
        
        if (Input.GetMouseButtonDown(0))
            inkParticle.Play();
        else if (Input.GetMouseButtonUp(0))
            inkParticle.Stop();
            
        parentController.localEulerAngles = new Vector3(
            Mathf.LerpAngle(parentController.localEulerAngles.x, 
            pressing ? RemapCamera(freeLookCamera.m_YAxis.Value, 0, 1, -25, 25) : 0, .3f), 
            angle.y, angle.z);
    }
    */

    void Update()
    {
        /* 找bug用
        Debug.Log("LOCK: " + GameState.IsInputLocked +
          " | MaxSpeedX: " + freeLookCamera.m_XAxis.m_MaxSpeed +
          " | Enabled: " + freeLookCamera.enabled);
        */

        if (GameState.IsInputLocked)
        {
            inkParticle.Stop();
            input.blockRotationPlayer = false;

            if (freeLookCamera != null)
            {
                freeLookCamera.m_XAxis.m_MaxSpeed = 0;
                freeLookCamera.m_YAxis.m_MaxSpeed = 0;
            }

            return;
        }

        if (freeLookCamera != null)
        {
            freeLookCamera.m_XAxis.m_MaxSpeed = baseXSpeed * CameraSettings.X;
            freeLookCamera.m_YAxis.m_MaxSpeed = baseYSpeed * CameraSettings.Y;
        }
        /*
        // 结算ui弹出的时候需要锁住游戏内的输入
        if (GameState.IsInputLocked)
        {
            if (!cameraDisabledByUI)
            {
                inkParticle.Stop();
                input.blockRotationPlayer = false;

                if (freeLookCamera != null)
                    freeLookCamera.enabled = false;

                cameraDisabledByUI = true;
            }
            return;
        }
        else
        {
            if (cameraDisabledByUI)
            {
                if (freeLookCamera != null)
                    freeLookCamera.enabled = true;

                cameraDisabledByUI = false;
            }
        }
        */

        Vector3 angle = parentController.localEulerAngles;
        bool pressing = Input.GetMouseButton(0);
        input.blockRotationPlayer = pressing;

        if (pressing)
        {
            VisualPolish();
            input.RotateToCamera(transform);
        }

        // inkParticle.Play(true);
        if (Input.GetMouseButtonDown(0))
        {
            //inkParticle.transform.position = splatGunNozzle.position;
            //inkParticle.transform.rotation = splatGunNozzle.rotation;
            inkParticle?.Play();
        }
        else if (Input.GetMouseButtonUp(0))
            inkParticle?.Stop();

        parentController.localEulerAngles = new Vector3(
            Mathf.LerpAngle(
                parentController.localEulerAngles.x,
                pressing ? RemapCamera(freeLookCamera.m_YAxis.Value, 0, 1, -25, 25) : 0, .3f),
            angle.y, angle.z);

        Debug.DrawRay(transform.position, transform.forward * 3, Color.blue);
        Debug.DrawRay(splatGunNozzle.position, splatGunNozzle.forward * 3, Color.red);
    }

    void VisualPolish()
    {
        if (!DOTween.IsTweening(parentController))
        {
            parentController.DOComplete();
            Vector3 forward = -parentController.forward;
            Vector3 localPos = parentController.localPosition;

            parentController.DOLocalMove(localPos - new Vector3(0, 0, .2f), .03f)
                .OnComplete(() => parentController.DOLocalMove(localPos, .1f).SetEase(Ease.OutSine));

            impulseSource.GenerateImpulse();
        }

        if (!DOTween.IsTweening(splatGunNozzle))
        {
            splatGunNozzle.DOComplete();
            splatGunNozzle.DOPunchScale(new Vector3(0, 1, 1) / 1.5f, .15f, 10, 1);
        }
    }

    float RemapCamera(float value, float from1, float to1, float from2, float to2)
    {
        return (value - from1) / (to1 - from1) * (to2 - from2) + from2;
    }
}
