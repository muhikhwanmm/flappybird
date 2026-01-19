using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnScript : MonoBehaviour
{
    float time = 0f;
    float timer = 1f;   // TETAP 1f, SESUAI PUNYAMU

    public GameObject pipa;

    // BATAS POSISI Y (TAMBAHAN AMAN)
    public float minY = -1.5f;
    public float maxY = 1.5f;

    void Update()
    {
        if (time <= 0)
        {
            Vector3 posisi = transform.position;

            // HANYA BARIS INI YANG BARU
            posisi.y = Random.Range(minY, maxY);

            Instantiate(pipa, posisi, Quaternion.identity);
            time = timer;
        }
        else
        {
            time -= Time.deltaTime;
        }
    }
}