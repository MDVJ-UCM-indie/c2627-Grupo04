using UnityEngine;

public class BoardCell : MonoBehaviour
{
    [SerializeField] GameObject movementPlane, selectionPlane;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetCell();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void LightOnCell()
    {
        movementPlane.SetActive(true);
    }

    public void LightOffCell()
    {
        movementPlane.SetActive(false);
    }

    public void SelectCell()
    {
        selectionPlane.SetActive(true);
    }

    public void DeselectCell()
    {
        selectionPlane.SetActive(false);
    }

    public void ResetCell()
    {
        movementPlane.SetActive(false);
        selectionPlane.SetActive(false);
    }
}
