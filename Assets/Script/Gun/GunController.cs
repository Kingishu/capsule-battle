using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunController : MonoBehaviour
{
    public Transform gunPoint;
    public Gun[] guns; //刚开始的枪
    private Gun equipGun; //目前装备的枪

    public void EquipGun(Gun gun)
    {
        if (equipGun != null)
        {
            Destroy(equipGun.gameObject);
        }

        equipGun = Instantiate(gun, gunPoint.position, gunPoint.rotation) as Gun;
        equipGun.transform.parent = gunPoint;
    }

    public void EquipGun(int index)
    {
        if (index<0||index>=guns.Length)
        {
            return;
        }
        if (equipGun != null)
        {
            Destroy(equipGun.gameObject);
        }
        equipGun = Instantiate(guns[index], gunPoint.position, gunPoint.rotation) as Gun;
        equipGun.transform.parent = gunPoint;
    }

    public void OnTriggerHold()
    {
        if (equipGun != null)
        {
            equipGun.OnTriggerHold();
        }
    }
    
    public void OnTriggerRelease()
    {
        if (equipGun != null)
        {
            equipGun.OnTriggerRelease();
        }
    }

    public void Aim(Vector3 aimPoint)
    {
        equipGun.Aim(aimPoint);
    }

    public float GetGunHeight
    {
        get
        {
            return gunPoint.position.y;
        }
    }

    public void Reload()
    {
        if (equipGun!=null)
        {
            equipGun.Reload();
        }
    }

    public int GetEquipGunCurrentBullets()
    {
       return equipGun.GetCurrentBullets();
    }

    public int GetEquipGunAllBullets()
    {
        return equipGun.GetAllBullets();
    }
    
}