using System.Collections.Generic;
using UnityEngine;
using static Constants;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] List<PieceType> pieceList;
    [SerializeField] GameObject genericPieceGO;
    [SerializeField] Transform modelPosition;
    [SerializeField] Transform playerPieces;
    [SerializeField] PieceManager pieceManager;
    GameObject selectedPiece;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //SelectPieceToPlace();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public GameObject GetNextPieceToPlace()
    {
        if (pieceList.Count > 0)
        {
            selectedPiece = Instantiate(genericPieceGO, modelPosition.position, Quaternion.identity, playerPieces);
            selectedPiece.GetComponent<Piece>().pieceManager = pieceManager;
            selectedPiece.GetComponent<Piece>().SetType(pieceList[0]);
            pieceList.RemoveAt(0);
            return selectedPiece;
        }
        else
            return null;
    }
}
