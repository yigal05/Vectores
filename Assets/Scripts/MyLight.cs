using System;
using UnityEngine;

public class MyLight : MonoBehaviour
{
    public PolygonCollider2D reference;
    public float size;
    public Color color;
    private PolygonCollider2D myCollider;
    
    //Vectores
    Vector2 normalPropia;
    Vector2 normalReferencia;
    Vector2 medio;
    Vector2 medioreferencia;
    private float productoPunto;
    

    private void Awake()
    {
        if (myCollider == null)
        {
            myCollider = GetComponent<PolygonCollider2D>();
        }
    }
    

    private void OnDrawGizmos()
    {
        if (myCollider == null) myCollider = GetComponent<PolygonCollider2D>();
        ObtenerNormal(myCollider, out normalPropia, out medio);
        ObtenerNormal(reference, out normalReferencia, out medioreferencia);
        Gizmos.color = color;
        Gizmos.DrawRay(medio, normalPropia * size);
        Gizmos.DrawRay(medioreferencia, normalReferencia * size);

    }

    bool ObtenerNormal(PolygonCollider2D contorno, out Vector2 normal, out Vector2 medioBorde)
    {
        normal= Vector2.zero;
        medioBorde = Vector2.zero;
        if (contorno == null || contorno.pathCount == 0) return false;
        Vector2[] puntos = contorno.GetPath(0);
        Vector2 puntoA= puntos[0];
        Vector2 puntoB= puntos[1];
        Vector2 borde= puntoB - puntoA;
        Vector2 normalLocal = new Vector2(borde.y, -borde.x).normalized;
        normal = contorno.transform.TransformVector(normalLocal).normalized;
        medioBorde= contorno.transform.TransformPoint((puntoA+puntoB)*0.5f);
        return true;

    }
}
