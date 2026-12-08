using ItemsOrbeDeseos;
using System;
using TMPro;
using UnityEngine;

public class ItemsOtros : ItemsInventario, IUsarItemOrbe
{
    #region Atributos Públicos:
    public bool Usable { get; set; }
    public bool HaceDaño { get; set; }
    public bool DaVida { get; set; }
    public int Energia { get; set; }
    public int Daño { get; set; }

    public event Action<int> AlUsarElItem;
    #endregion

    #region Atributos Privados:

    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        Descripcion += "\nPuedes venderlo por " + Precio + " monedas.";
    }
    #endregion

    #region Métodos Públicos:
    public void Usar(TextMeshProUGUI DescripcionUso)
    {
        if (Usable)
        {

        }
        else DescripcionUso.text = "No puedes usar este item.";
    }
    #endregion
}
