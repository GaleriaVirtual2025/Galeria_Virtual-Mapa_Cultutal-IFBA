using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerVision : MonoBehaviour
{
    public Camera Camera;
    public LayerMask piece;
    bool see;
    bool isHittingSamePiece = false; 

    IHitable obj = null;
    private IHitable previousObj;

    void Update()
    {
        see = Input.GetMouseButtonDown(0);

        if(GameManager.instance.isPaused == false)
        {
            See();
        }
        else
        {
            CanvasGallery.Instance.HideUI();
        }

        Debug.DrawRay(Camera.transform.position, Camera.transform.forward * 10f, Color.red);
    }

    void See()
    {
        RaycastHit hit;

        if (Physics.Raycast(Camera.transform.position, Camera.transform.forward, out hit, 10f, piece))
        {
            obj = hit.transform.GetComponent<IHitable>();

            if (see && obj != null)
            {
                if (obj == previousObj)
                {
                    if (isHittingSamePiece)
                    {
                        obj.NoHit(isHittingSamePiece);
                        isHittingSamePiece = false;
                    }
                    else
                    {
                        obj.Hit();
                        isHittingSamePiece = true;
                    }
                }
                else
                {
                    obj.Hit();
                    isHittingSamePiece = true;
                }
            }
        }
        else
        {
            if (previousObj != null)
            {
                previousObj.NoHit(isHittingSamePiece);
                isHittingSamePiece = false;
            }

            if(CanvasGallery.Instance != null)
                CanvasGallery.Instance.HideUI();
        }

        previousObj = obj;
    }
}
