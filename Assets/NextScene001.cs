using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextScene001 : MonoBehaviour
{

    public void OnTapNextScene()
    {
        if (SceneManager.GetActiveScene().name == "Stage001")
            SceneManager.LoadScene("Stage002");
        else if (SceneManager.GetActiveScene().name == "Stage002")
            SceneManager.LoadScene("Stage04");
        else if (SceneManager.GetActiveScene().name == "Stage04")
            SceneManager.LoadScene("Stage01");
        else if (SceneManager.GetActiveScene().name == "Stage01")
            SceneManager.LoadScene("Stage02");
        else if (SceneManager.GetActiveScene().name == "Stage02")
            SceneManager.LoadScene("Title");



    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
