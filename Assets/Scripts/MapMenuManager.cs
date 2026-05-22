using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapMenuManager : MonoBehaviour
{
    public Action[] opciones;

    void Awake()
    {
        opciones = new Action[]
        {
            Opcion1,
            Opcion2,
            Opcion3,
            Opcion4,
            Opcion5,
            Opcion6,
            Opcion7,
            Opcion8
        };
    }

    public void Opcion1()
    {
        Debug.Log("Boton hablar");
    }

    public void Opcion2()
    {
        Debug.Log("Boton objetos");
    }

    public void Opcion3()
    {
        Debug.Log("Boton PSI");
    }

    public void Opcion4()
    {
        Debug.Log("Boton equipo");
    }

    public void Opcion5()
    {
        Debug.Log("Boton interactuar");
    }

    public void Opcion6()
    {
        Debug.Log("Opción estatus");
    }

    public void Opcion7()
    {
        Debug.Log("Boton guardar");
        SceneManager.LoadScene("main_menu");
    }

    public void Opcion8()
    {
        Debug.Log("Boton salir");
        SceneManager.LoadScene("main_menu");
    }

    public void Salir()
    {
        Debug.Log("Salir del juego");
        Application.Quit();
    }
}