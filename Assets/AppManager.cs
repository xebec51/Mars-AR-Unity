using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Wajib ada untuk pindah scene

public class AppManager : MonoBehaviour
{
    // Fungsi untuk pindah ke scene AR
    public void MulaiGame()
    {
        // Pastikan nama scene AR Anda persis "Ar" (huruf besar/kecil berpengaruh)
        SceneManager.LoadScene("AR");
    }

    // Fungsi untuk keluar aplikasi
    public void KeluarAplikasi()
    {
        Application.Quit();
    }
}