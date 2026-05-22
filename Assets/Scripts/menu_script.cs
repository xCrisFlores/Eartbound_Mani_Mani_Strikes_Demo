using UnityEngine;
using UnityEngine.SceneManagement;
public class menu_script : MonoBehaviour
{

    // Update is called once per frame
    void Start()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            SceneManager.LoadScene("inicio");
        }
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Return))
        {
            SceneManager.LoadScene("inicio");
        }

    }
}
