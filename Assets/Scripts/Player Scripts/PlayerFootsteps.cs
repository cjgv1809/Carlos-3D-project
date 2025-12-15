using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    private AudioSource footstepSound;
    [SerializeField] private AudioClip[] footstepClip;

    private CharacterController controller;
    private PlayerMovement movement;

    private float accumulatedDistance;

    public float stepDistance;
    public float volumeMin;
    public float volumeMax;

    void Awake()
    {
        footstepSound = GetComponent<AudioSource>();
        controller = GetComponentInParent<CharacterController>();
        movement = GetComponentInParent<PlayerMovement>();
    }

    void Update()
    {
        UpdateFootstepSettings();
        CheckToPlayFootstepSound();
    }

    void UpdateFootstepSettings()
    {
        if (movement == null) return;

        float speed = movement.speed;

        // WALK (speed 3–6)
        if (speed >= 3f && speed < 7f)
        {
            stepDistance = 1.4f;
            volumeMin = 0.4f;
            volumeMax = 0.6f;
        }
        // SPRINT (speed >= 7)
        else if (speed >= 7f)
        {
            stepDistance = 1.0f;
            volumeMin = 0.9f;
            volumeMax = 1f;
        }
        // CROUCH (speed < 3)
        else
        {
            stepDistance = 1.8f;
            volumeMin = 0.1f;
            volumeMax = 0.1f;
        }
    }

    void CheckToPlayFootstepSound()
    {
        if (!controller.isGrounded)
            return;

        float realSpeed = controller.velocity.magnitude;

        if (realSpeed > 0.1f)
        {
            accumulatedDistance += realSpeed * Time.deltaTime;

            if (accumulatedDistance > stepDistance)
            {
                footstepSound.volume = Random.Range(volumeMin, volumeMax);
                footstepSound.clip = footstepClip[Random.Range(0, footstepClip.Length)];
                footstepSound.Play();

                accumulatedDistance = 0f;
            }
        }
        else
        {
            accumulatedDistance = 0f;
        }
    }
}
