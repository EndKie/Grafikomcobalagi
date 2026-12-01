using UnityEngine;
using UnityEngine.InputSystem; // Wajib untuk Starter Assets (New Input System)

public class WeaponToggle : MonoBehaviour
{
    [Header("Referensi Senjata")]
    [Tooltip("Masukkan objek model 3D Sci-Fi Gun di sini")]
    public GameObject weaponModel;

    [Tooltip("Masukkan komponen script PlayerShooter di sini agar tidak bisa menembak saat senjata disimpan")]
    public MonoBehaviour shooterScript;

    [Tooltip("Opsional: Masukkan UI Crosshair agar ikut tersembunyi saat senjata disimpan")]
    public GameObject crosshairUI;

    [Header("Pengaturan")]
    public bool startEquipped = true;
    private bool isEquipped;

    void Start()
    {
        isEquipped = startEquipped;
        ApplyWeaponState();
    }

    void Update()
    {
        // Tekan tombol Q atau angka 1 untuk menyimpan / mengeluarkan senjata
        if (Keyboard.current != null &&
           (Keyboard.current.qKey.wasPressedThisFrame || Keyboard.current.digit1Key.wasPressedThisFrame))
        {
            ToggleWeapon();
        }
    }

    public void ToggleWeapon()
    {
        isEquipped = !isEquipped;
        ApplyWeaponState();
    }

    private void ApplyWeaponState()
    {
        // 1. Sembunyikan / tampilkan semua mesh visual senjata (termasuk child-nya)
        if (weaponModel != null)
        {
            foreach (Renderer r in weaponModel.GetComponentsInChildren<Renderer>(true))
            {
                r.enabled = isEquipped;
            }

            // Matikan juga lampu senjata (SciFiGunLight) jika ada
            foreach (Light l in weaponModel.GetComponentsInChildren<Light>(true))
            {
                l.enabled = isEquipped;
            }
        }

        // 2. Nonaktifkan kemampuan menembak saat senjata disembunyikan
        if (shooterScript != null)
        {
            shooterScript.enabled = isEquipped;
        }

        // 3. Sembunyikan / tampilkan titik bidik (Crosshair)
        if (crosshairUI != null)
        {
            crosshairUI.SetActive(isEquipped);
        }
    }
}