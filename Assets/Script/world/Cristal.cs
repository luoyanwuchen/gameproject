using UnityEngine;
using UnityEngine.SceneManagement;

public class Cristal : CollectbleItem
{
    public string Outsideworld = "Outside";
    public string Insideworld = "Inside";
    public override void pickup()
    {
        WorldSwitcher.SetInner(true);
        SceneManager.LoadScene(Insideworld);
    }

    public override void drop()
    {
        WorldSwitcher.SetInner(false);
        SceneManager.LoadScene(Outsideworld);
    }
}
