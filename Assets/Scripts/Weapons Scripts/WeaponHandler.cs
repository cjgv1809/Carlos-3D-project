using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponHandler : MonoBehaviour
{
    private Animator anim;

    public WeaponAim weaponAim;

    [SerializeField]
    private GameObject muzzleFlash;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip reloadClip;

    public WeaponFireType fireType;
    public WeaponBulletType bulletType;

    public GameObject attackPoint;

    void Awake()
    {
        anim = GetComponent<Animator>();

        if (muzzleFlash != null)
            muzzleFlash.SetActive(false);

        if (attackPoint != null)
            attackPoint.SetActive(false);
    }

    // --------------------------
    // ANIMACIONES
    // --------------------------

    public void ShootAnimation()
    {
        if (anim != null)
            anim.SetTrigger(AnimationTags.SHOOT_TRIGGER);
    }

    public void Aim(bool canAim)
    {
        if (anim != null)
            anim.SetBool(AnimationTags.AIM_PARAMETER, canAim);
    }

    // --------------------------
    // EFECTOS VISUALES
    // --------------------------

    public void EnableMuzzleFlash()
    {
        if (muzzleFlash != null)
            muzzleFlash.SetActive(true);
    }

    public void DisableMuzzleFlash()
    {
        if (muzzleFlash != null)
            muzzleFlash.SetActive(false);
    }

    // --------------------------
    // SONIDOS
    // --------------------------

    public void PlayShootSound()
    {
        if (audioSource != null && shootClip != null)
            audioSource.PlayOneShot(shootClip);
        // PlayOneShot = permite repetir el sonido continuamente (solución al rifle)
    }

    public void PlayReloadSound()
    {
        if (audioSource != null && reloadClip != null)
            audioSource.PlayOneShot(reloadClip);
    }

    // --------------------------
    // ATAQUE CUERPO A CUERPO
    // --------------------------

    public void TurnOnAttackPoint()
    {
        if (attackPoint != null)
            attackPoint.SetActive(true);
    }

    public void TurnOffAttackPoint()
    {
        if (attackPoint != null && attackPoint.activeInHierarchy)
            attackPoint.SetActive(false);
    }

    // --------------------------
    // COMPATIBILIDAD CON ANIMATION EVENTS
    // --------------------------

    public void TurnOnMuzzleFlash() => EnableMuzzleFlash();
    public void TurnOffMuzzleFlash() => DisableMuzzleFlash();
}
