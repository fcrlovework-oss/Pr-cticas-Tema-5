using ItemsOrbeDeseos;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ItemsOtros : ItemsInventario, IUsarItemOrbe
{
    #region Atributos Públicos:
    [field: SerializeField] public bool Usable { get; set; }
    [field: SerializeField] public bool HaceDaño { get; set; }
    [field: SerializeField] public bool DaVida { get; set; }
    [field: SerializeField] public int Energia { get; set; }
    [field: SerializeField] public int Daño { get; set; }

    public event Action<int> AlUsarElItem;
    #endregion

    #region Atributos Privados:
    private string _descripcionAAñadir;
    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        _descripcionAAñadir = "\nPuedes venderlo por " + Precio + " monedas.";
        ActualizarDescripcion(_descripcionAAñadir);
    }
    #endregion

    #region Métodos Privados:
    
    #endregion

    #region Métodos Públicos:
    public void Usar(TextMeshProUGUI DescripcionUso)
    {
        if (Usable)
        {
            if (HaceDaño)
            {
                AlUsarElItem?.Invoke(-Daño);
                DescripcionUso.text = "¡Recibiste " + Daño + " puntos de daño!.";
            }
            else if (DaVida)
            {
                AlUsarElItem?.Invoke(Energia);
                DescripcionUso.text = "¡Recibiste " + Energia + " puntos de energía!.";
            }
        }
        else DescripcionUso.text = "No puedes usar este item.";
    }
    #endregion
}
