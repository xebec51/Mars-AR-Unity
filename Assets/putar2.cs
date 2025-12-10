using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class putar2 : MonoBehaviour
{
    public float kecepatanPutar = 50f; // Kecepatan rotasi objek
    private bool rotateStatus = false; // Status awal: diam (false)

    // Update dipanggil setiap frame
    void Update()
    {
        // Jika status rotasi aktif (true), maka putar objek
        if (rotateStatus)
        {
            // Berputar pada sumbu Y (Vector3.up)
            transform.Rotate(Vector3.up * Time.deltaTime * kecepatanPutar);
        }
    }

    // Fungsi ini akan dipanggil saat tombol ditekan
    public void ToggleRotasi()
    {
        // Mengubah status: jika true jadi false, jika false jadi true
        rotateStatus = !rotateStatus;
    }
}