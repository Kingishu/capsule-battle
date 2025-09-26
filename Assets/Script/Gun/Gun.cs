using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class Gun : MonoBehaviour
{
    public enum FireMode
    {
        Auto,
        Burst,
        Single
    }

    public FireMode fireMode;
    public int burstCount;
    private int remainingBurstCount;
    private bool triggerReleasedSinceLastShoot;

    public Transform[] projectileSpawn;
    public Projectile projectile;
    public float msBetweenShoots = 100;
    public float muzzleVelocity = 35;
    public int projectilesPerMag;
    public float reloadTime;

    private float nextShootTime;

    public Transform sheel;
    public Transform sheelPoint;

    private Flash flash;

    private int projectilesRemainingInMag;
    private bool isReloading;

    private float recoilAngle;
    public Vector2 kickMinMax;
    public Vector2 recoilAngleMinMax;
    public float recoilMoveSettleSpeed = 0.1f;
    public float recoilRotateSettleSpeed = 0.1f;

    public AudioClip shootClip;
    public AudioClip reloadClip;

    private void Awake()
    {
        flash = GetComponent<Flash>();
    }

    private void Start()
    {
        remainingBurstCount = burstCount;
        projectilesRemainingInMag = projectilesPerMag;
        triggerReleasedSinceLastShoot = true;
    }

    private Vector3 currentPositionSmoothSpeed;
    private float currentAngleSmoothSpeed;

    private void LateUpdate()
    {
        transform.localPosition =
            Vector3.SmoothDamp(transform.localPosition, Vector3.zero, ref currentPositionSmoothSpeed,
                recoilMoveSettleSpeed);
        recoilAngle = Mathf.SmoothDamp(recoilAngle, 0, ref currentAngleSmoothSpeed, recoilRotateSettleSpeed);
        transform.localEulerAngles = transform.localEulerAngles + Vector3.left * recoilAngle;
    }

    private void Shoot()
    {
        if (!isReloading && Time.time > nextShootTime && projectilesRemainingInMag > 0)
        {
            if (fireMode == FireMode.Burst)
            {
                if (remainingBurstCount == 0)
                {
                    return;
                }

                remainingBurstCount--;
            }
            else if (fireMode == FireMode.Single)
            {
                if (!triggerReleasedSinceLastShoot)
                {
                    return;
                }
            }

            for (int i = 0; i < projectileSpawn.Length; i++)
            {
                if (projectilesRemainingInMag == 0)
                {
                    break;
                }

                projectilesRemainingInMag--;
                nextShootTime = Time.time + msBetweenShoots / 1000;
                Projectile newProjectile =
                    Instantiate(projectile, projectileSpawn[i].position, projectileSpawn[i].rotation) as Projectile;
                newProjectile.SetSpeed(muzzleVelocity);
            }
            AudioManager.instance.PlaySound(shootClip,transform.position);
            //发射弹壳
            Instantiate(sheel, sheelPoint.position, sheelPoint.rotation);
            flash.Activate();
        }

        transform.localPosition -= Vector3.right * Random.Range(kickMinMax.x, kickMinMax.y);
        recoilAngle += Random.Range(recoilAngleMinMax.x, recoilAngleMinMax.y);
        recoilAngle = Mathf.Clamp(recoilAngle, 0, 30);
    }

    public void Aim(Vector3 aimPoint)
    {
        if (isReloading)
        {
            return;
        }
        Vector3 newPlayerTransform = new Vector3(transform.position.x, 0, transform.position.z);
        Vector3 newAimPoint = new Vector3(aimPoint.x, 0, aimPoint.z);
        float dis = (newPlayerTransform - newAimPoint).sqrMagnitude;
        if (dis > 1f)
        {
            transform.LookAt(aimPoint);
        }
        else
        {
            return;
        }
    }

    public void Reload()
    {
        if (!isReloading&&projectilesPerMag!=projectilesRemainingInMag)
        {
            StartCoroutine(AnimateReload());
        }
    }

    IEnumerator AnimateReload()
    {
        isReloading = true;
        yield return new WaitForSeconds(.2f);
        float reloadSpeed = 1f / reloadTime;
        float percent = 0;
        Vector3 initRotation = transform.localEulerAngles;
        float maxReloadAngle = 30;
        while (percent < 1)
        {
            percent += Time.deltaTime * reloadSpeed;
            float interpolation = (-Mathf.Pow(percent, 2) + percent) * 4;
            float reloadAngle = Mathf.Lerp(0, maxReloadAngle, interpolation);
            transform.localEulerAngles = initRotation + Vector3.left * reloadAngle;
            yield return null;
        }
        AudioManager.instance.PlaySound(reloadClip,transform.position);
        isReloading = false;
        projectilesRemainingInMag = projectilesPerMag;
    }

    public int GetCurrentBullets()
    {
        return projectilesRemainingInMag ;
    }

    public int GetAllBullets()
    {
        return projectilesPerMag;
    }

    public void OnTriggerHold()
    {
        Shoot();
        triggerReleasedSinceLastShoot = false;
    }

    public void OnTriggerRelease()
    {
        remainingBurstCount = burstCount;
        triggerReleasedSinceLastShoot = true;
    }
}