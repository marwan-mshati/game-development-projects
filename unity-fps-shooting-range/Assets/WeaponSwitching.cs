using UnityEngine;
using TMPro;
using System.Collections;

public class WeaponSwitching : MonoBehaviour
{
    public int selectedWeapon = 0;

    private SoundManger soundManager;
    public Camera fpsCam;
    public GameObject impactEffect;
    public TextMeshProUGUI scoreText;
    public Animator animator;
    public ParticleSystem muzzleFlash;

    public float damage = 30f;
    public float range = 100f;
    public float impactForce = 60f;
    public float fireRate = 15f;
    public int maxAmmo = 20;
    public float reloadTime = 2f;

    private int currentAmmo;
    private bool isReloading = false;
    private float nextTimeToFire = 0f;
    private float score;

    private Gun[] weapons;

    void Start()
    {
        soundManager = Object.FindFirstObjectByType<SoundManger>();
        weapons = GetComponentsInChildren<Gun>();


        foreach (Gun weapon in weapons)
        {
            weapon.gameObject.SetActive(false);
        }
        currentAmmo = maxAmmo;
        SelectWeapon();
    }

    void Update()
    {
        int previousWeapon = selectedWeapon;

        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            if (selectedWeapon >= transform.childCount - 1)
            {
                selectedWeapon = 0;
            }
            else
            {
                selectedWeapon++;
            }
        }

        if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            if (selectedWeapon <= 0)
            {
                selectedWeapon = transform.childCount - 1;
            }
            else
            {
                selectedWeapon--;
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            selectedWeapon = 0;
        }
        if (Input.GetKeyDown(KeyCode.Alpha2) && transform.childCount >= 2)
        {
            selectedWeapon = 1;
        }
        if (Input.GetKeyDown(KeyCode.Alpha3) && transform.childCount >= 3)
        {
            selectedWeapon = 2;
        }
        if (Input.GetKeyDown(KeyCode.Alpha4) && transform.childCount >= 4)
        {
            selectedWeapon = 3;
        }
        if (Input.GetKeyDown(KeyCode.Alpha5) && transform.childCount >= 5)
        {
            selectedWeapon = 4;
        }

        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmo && !isReloading)
        {
            StartCoroutine(Reload());
        }

        if (currentAmmo <= 0 && !isReloading)
        {
            StartCoroutine(Reload());
        }

        if (!isReloading && Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + 1f / fireRate;
            Shoot();
        }

        if (previousWeapon != selectedWeapon)
        {
            SelectWeapon();
        }
    }

    void SelectWeapon()
    {
        int i = 0;
        foreach (Transform weapon in transform)
        {
            if (i == selectedWeapon)
            {
                weapon.gameObject.SetActive(true);
            }
            else
            {
                weapon.gameObject.SetActive(false);
            }
            i++;
        }
    }

    IEnumerator Reload()
    {
        isReloading = true;
        animator.SetBool("Reloading", true);

        yield return new WaitForSeconds(reloadTime - 0.25f);
        animator.SetBool("Reloading", false);
        yield return new WaitForSeconds(0.25f);

        currentAmmo = maxAmmo;
        isReloading = false;
    }

    void Shoot()
    {
        if (PauseMenu.isPaused == false)
        {


            muzzleFlash.Play();
            soundManager.Play("Shooting");

            currentAmmo--;

            RaycastHit hit;

            if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
            {
                if (hit.transform.CompareTag("ShootingWall"))
                {
                    score += 20;
                    UpdateScoreText();
                }
                if (hit.transform.CompareTag("NPC"))
                {
                    score += 30;
                    UpdateScoreText();
                }
                else
                {
                    Debug.Log(hit.transform.name);
                }

                Target target = hit.transform.GetComponent<Target>();
                if (target != null)
                {
                    target.TakeDamage(damage);
                }

                if (impactEffect != null)
                {
                    GameObject impactInstance = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                    Destroy(impactInstance, 2f);
                }

                if (hit.rigidbody != null)
                {
                    hit.rigidbody.AddForce(hit.normal * impactForce);
                }
            }
        }
    }
    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}
