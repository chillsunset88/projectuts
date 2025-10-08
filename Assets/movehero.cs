// using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class movehero : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float h;
    public float v;

    public float speed = 5.0f;
    Animator anim;


    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        h = Input.GetAxis("Horizontal");
        v = Input.GetAxis("Vertical");

        //perputaran berdasarkan posisi kamera
        if (h != 0 || v != 0)
        {
            Vector3 targetDirection = new Vector3(h, 0, v);
            targetDirection = Camera.main.transform.TransformDirection(targetDirection);
            targetDirection.y = 0.0f;

            Quaternion targetRotation = Quaternion.LookRotation(targetDirection, Vector3.up);
            this.transform.rotation = targetRotation;

            anim.SetBool("jalan", true);


        }
        else
        {

            anim.SetBool("jalan", false);
        }

        this.transform.position += Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up) * v * Time.deltaTime * speed;
        this.transform.position += Vector3.ProjectOnPlane(Camera.main.transform.right, Vector3.up) * h * Time.deltaTime * speed;


        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetBool("lompat", true);
        }

        // Reset setelah animasi Jump selesai
        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName("Gunslinger_Jump_01") && stateInfo.normalizedTime >= 1.0f)
        {
            anim.SetBool("lompat", false);
        }

    }
}