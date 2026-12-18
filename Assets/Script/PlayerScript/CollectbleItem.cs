using UnityEngine;

public class CollectbleItem : MonoBehaviour
{
    public string ItemName;
    public GameObject outliner;
    public void SetHighlight(bool enable)
    {
        if (outliner != null)
            outliner.SetActive(enable);
    }

    public virtual void pickup()
    {
        SetHighlight(false);
    }

    public virtual void drop()
    {
        SetHighlight(true);
    }
}

