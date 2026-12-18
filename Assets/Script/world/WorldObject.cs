using UnityEngine;

public class WorldObject : MonoBehaviour
{
    public bool shoInInner = true;

    Renderer[] renderers;
    Collider[] colliders;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider > ();
        
    }

    private void OnEnable()
    {
        WorldSwitcher.OnWorldChange += Refresh;
        Refresh();
    }
    private void OnDisable()
    {
        WorldSwitcher.OnWorldChange -= Refresh;
    }

    void Refresh()
    {
        if (WorldSwitcher.IsInner)
        {
            Debug.Log("current word is inner");
        }
        else
        {
            Debug.Log("current word is Outside");
        }
    }


   
}
