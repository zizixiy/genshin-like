using System;
using System.Collections;
using System.Collections.Generic;

using Cinemachine;
using UnityEngine;

namespace GenshinlmpactMovementSystem
{
    public class CameraZoom : MonoBehaviour
    {
        [SerializeField][Range(0f, 10f)] private float defaultDistance = 5f;//默认
        [SerializeField][Range(0f, 10f)] private float minimumDistance = 0.8f;//小
        [SerializeField][Range(0f, 10f)] private float maximumDistance = 8f;

        [SerializeField][Range(0f, 10f)] private float smoothing = 6f;//平滑距离插值
        [SerializeField][Range(0f, 10f)] private float zoomSensitivity = 5f;

        private CinemachineFramingTransposer framingTransposer;
        private CinemachineInputProvider inputProvider;

        private float currentTargetDistance;

        private void Awake()
        {
            framingTransposer=GetComponent<CinemachineVirtualCamera>().GetCinemachineComponent<CinemachineFramingTransposer>();
            inputProvider = GetComponent<CinemachineInputProvider>();

            currentTargetDistance = defaultDistance;
        }

        private void Update()
        {
            Zoom();
        }

        private void Zoom()
        {
            float zoomVale = inputProvider.GetAxisValue(2)* zoomSensitivity;

            currentTargetDistance = Mathf.Clamp(currentTargetDistance + zoomVale, minimumDistance, maximumDistance);

            float currentDistance = framingTransposer.m_CameraDistance;
            if (currentDistance == currentTargetDistance)
            {
                return;
            }

            float lerpedZoomValue=Mathf.Lerp(currentDistance, currentTargetDistance, smoothing * Time .deltaTime);

            framingTransposer.m_CameraDistance = lerpedZoomValue;
        }
    }
}
