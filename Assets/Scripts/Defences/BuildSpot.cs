using UnityEngine;

public sealed class BuildSpot : MonoBehaviour
{
    public GameManager GameManager;

    private Tower tower;
    private Renderer spotRenderer;
    private Color availableColor;

    private void Awake()
    {
        spotRenderer = GetComponent<Renderer>();
        availableColor = spotRenderer.material.color;
    }

    private void OnMouseDown()
    {
        if (tower != null || GameManager == null || !GameManager.TrySpendGold(GameManager.TowerCost))
        {
            return;
        }

        GameObject towerObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        towerObject.name = "Arrow Tower";
        towerObject.transform.position = transform.position + Vector3.up * 0.7f;
        towerObject.transform.localScale = new Vector3(0.8f, 1.2f, 0.8f);
        towerObject.GetComponent<Renderer>().material.color = new Color(0.74f, 0.67f, 0.42f);

        GameObject turret = GameObject.CreatePrimitive(PrimitiveType.Cube);
        turret.name = "Tower Top";
        turret.transform.SetParent(towerObject.transform);
        turret.transform.localPosition = Vector3.up * 0.65f;
        turret.transform.localScale = new Vector3(1.15f, 0.25f, 1.15f);
        turret.GetComponent<Renderer>().material.color = new Color(0.42f, 0.32f, 0.22f);

        tower = towerObject.AddComponent<Tower>();
        spotRenderer.material.color = new Color(0.12f, 0.2f, 0.24f);
    }

    private void OnMouseEnter()
    {
        if (tower == null)
        {
            spotRenderer.material.color = Color.cyan;
        }
    }

    private void OnMouseExit()
    {
        if (tower == null)
        {
            spotRenderer.material.color = availableColor;
        }
    }
}

