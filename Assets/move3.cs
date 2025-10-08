using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move3 : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    Animator anim;
    Transform cam; // reference camera

    void Start()
    {
        anim = GetComponent<Animator>();
        cam = Camera.main.transform; // ambil kamera utama
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // --- Movement relatif kamera ---
        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;

        // Biar ga bikin karakter miring ke atas/bawah
        camForward.y = 0f;
        camRight.y = 0f;

        Vector3 movement = (camForward * v + camRight * h).normalized;

        // --- Gerak + animasi ---
        if (movement.magnitude >= 0.1f)
        {
            transform.Translate(movement * speed * Time.deltaTime, Space.World);
            anim.SetBool("jalan", true);

            // Rotasi ke arah gerakan
            Quaternion toRotation = Quaternion.LookRotation(movement, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, 720 * Time.deltaTime);
        }
        else
        {
            anim.SetBool("jalan", false);
        }

        // --- Jump ---
        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetBool("isJump", true);
        }

        // Reset setelah animasi Jump selesai
        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName("Jump") && stateInfo.normalizedTime >= 1.0f)
        {
            anim.SetBool("isJump", false);
        }
    }

    // // Opsional: kalau kamu pakai Animation Event di akhir clip
    // public void OnJumpEnd()
    // {
    //     anim.SetBool("isJump", false);
    // }
}