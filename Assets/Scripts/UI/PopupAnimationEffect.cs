using System;
using FMOD.Studio;
using FMODUnity;
using PrimeTween;
using UnityEngine;
using UnityEngine.Serialization;

public class PopupAnimationEffect : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private ShakeSettings tweenObject;
    [SerializeField] private Transform tweenTransform;
    private void Start()
    {
        Animate();
    }
    private void OnEnable()
    {
        Animate();
    }

    private void Animate()
    {
        if (tweenTransform == null) tweenTransform = transform; //if no transform is selected in Inspector, the script would just grab the transform from the GameObject it's attached to
        Tween.PunchScale(tweenTransform, tweenObject);
    }

}
