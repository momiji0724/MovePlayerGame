using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using Unity.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    string sceneName;

    public float speed = 30.0f;
    private Rigidbody rigidBody;
    [SerializeField] private GameObject goalText;
    [SerializeField] private GameObject failText;
    private bool goalOn;
    [SerializeField] private GameObject bullet;
    [SerializeField] private float bulletSpeed = 30;

    [SerializeField] ParticleSystem explosopnParticle;
    [SerializeField] ParticleSystem goalParticle;

    [SerializeField] private AudioPlayer audioPlayer;
    [SerializeField] private float volume = 1.0f;
    [SerializeField] private AudioClip audioClipDeath;

    private AudioSource audioSource;
    private float height;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Goal")
        {
            other.gameObject.GetComponent<Renderer>().material.color = Color.red;
            rigidBody.AddForce(-rigidBody.velocity.x * 0.8f, 0, -rigidBody.velocity.z * 0.8f, ForceMode.Impulse);
            goalText.gameObject.SetActive(true);
            goalOn = true;
            goalParticle.transform.position = this.transform.position;
            goalParticle.Play();


        }
    }

    public void RetryButton()
    {
        SceneManager.LoadScene(sceneName);
    }

    public void TitleBackButton()
    {
        SceneManager.LoadScene("Title");
    }


    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Kill")
        {
            Death();
        }

        if (collision.gameObject.tag == "Enemy")
        {
            Death();
        }


        if (collision.gameObject.tag == "Bounce")
        {
            StartCoroutine(WaitKeyInput());
        }
    }

    private void Death()
    {
        this.gameObject.SetActive(false);
        explosopnParticle.transform.position = this.transform.position;
        explosopnParticle.Play();
        failText.gameObject.SetActive(true);
        audioPlayer.PlayAudio(audioClipDeath, volume);

    }

    IEnumerator WaitKeyInput()
    {
        this.gameObject.GetComponent<PlayerController>().enabled = false;
        yield return new WaitForSeconds(1.0f);
        this.gameObject.GetComponent<PlayerController>().enabled = true;
    }

    // Start is called before the first frame update
    void Start()
    {
        sceneName = SceneManager.GetActiveScene().name;

        if (audioPlayer == null)
        {
            audioPlayer = FindObjectOfType<AudioPlayer>();
        }

        rigidBody = GetComponent<Rigidbody>();
        goalText.gameObject.SetActive(false);
        failText.gameObject.SetActive(false);
        goalOn = false;

        this.height = this.transform.position.y - 3;
    }

    // Update is called once per frame
    void Update()
    {
        float x = Input.GetAxis("Horizontal") * Time.deltaTime * speed;
        float Z = Input.GetAxis("Vertical") * Time.deltaTime * speed;
        
        rigidBody.AddForce(x,0,Z,ForceMode.Impulse);

        if(transform.position.y < height)
        {
            Death();
        }

        var moveDirection = new Vector3(x, 0, Z);
        if(moveDirection != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            var bulletGb = Instantiate(bullet,transform.position + transform.forward, transform.rotation);
            var bulletRb = bulletGb.GetComponent<Rigidbody>();
            bulletRb.AddForce(transform.forward * bulletSpeed,ForceMode.Impulse);

            Destroy(bulletGb,2.0f);
        }
    }
}
