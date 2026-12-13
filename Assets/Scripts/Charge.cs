using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Charge : MonoBehaviour
{
    public GameObject ChargePrefab;
    public GameObject GunHolder;
    public float projectileMaxSpeed = 10f;
    public int charge = 0;
    public TextMeshPro chargeText;
    private GameObject projectile;
    public float recoilForce = 10f;
    public int recoilThreshold = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            UpdateCharge(charge + 1);
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            UpdateCharge(0);
        }
    }

    void UpdateCharge(int newCharge)
    {
        if (newCharge == 0)
        {
            if (projectile == null) return;
            chargeText.text = "";
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, -10f));
            Vector2 direction = (mouseWorldPos - transform.position).normalized;
            float projectileSpeed = projectileMaxSpeed / (charge + 5);
            projectile.GetComponent<ProjectileShoot>().Shoot(direction * projectileSpeed, charge);
            projectile.transform.SetParent(null);
            projectile = null;

            if (charge > recoilThreshold)
            {
                
            }
        }
        else if (newCharge == 1)
        {
            projectile = Instantiate(ChargePrefab);
            projectile.transform.SetParent(GunHolder.transform);
            projectile.transform.localPosition = new Vector3(2.65f, 0.5f, 0);
            projectile.transform.localScale = new Vector3(0.02f, 0.02f, 0.02f);
            chargeText.text = newCharge.ToString();
        } else if (newCharge == 12)
        {
            charge = 11;
            return;
        }
        else
        {
            projectile.transform.localPosition = new Vector3(2.6f + newCharge * 0.05f, 0.5f, 0);
            float scale = 0.01f + newCharge * 0.01f;
            projectile.transform.localScale = new Vector3(scale, scale, scale);
            chargeText.text = newCharge.ToString();
        }
        charge = newCharge;
    }
}
