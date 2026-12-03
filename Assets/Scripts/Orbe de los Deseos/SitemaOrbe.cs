using ItemsOrbeDeseos;
using System;
using UnityEngine;

public class SitemaOrbe : MonoBehaviour
{
    #region Atributos Públicos:
    public event Action<BotonIngredientesMezcla, BotonIngrediente> DevuelvesIngredienteMezcla;
    #endregion

    #region Atributos Privados:
    [SerializeField] private ItemLuces[] _lucesMezcla = new ItemLuces[2];
    [SerializeField] private BotonIngredientesMezcla[] _ingredienteMezcla = new BotonIngredientesMezcla[2];
    #endregion

    #region Métodos Básicos:

    #endregion

    #region Métodos Personalizados:
    public void TomamosIngredientes(ItemLuces[] _ItemsIngredientes)
    {
        _lucesMezcla = _ItemsIngredientes;

    }

    

    public void AñadoIngredienteALaOrbe(ItemLuces luz, BotonIngrediente botonIngredienteItem, BotonIngredientesMezcla[] botonesIngredientes)
    {
        for (int i = 0; i < botonesIngredientes.Length; i++)
        {
            if (botonesIngredientes[i].ItemIngrediente == null)
            {
                if (luz.Cantidad > 0)
                {
                    botonesIngredientes[i].ItemIngrediente = luz;
                    botonesIngredientes[i].VincularPanelIngrente(botonIngredienteItem);
                    botonesIngredientes[i].AlpulsarIngredienteMezcla += (ItemMezcla, botonIngredienteItem) => DevuelvesIngredienteMezcla?.Invoke(ItemMezcla, botonIngredienteItem);
                    luz.Cantidad -= 1;
                    botonIngredienteItem.ActualizarCantidad();
                    break;
                }
            }
        }
    }

    public void DevuelvoIngrediente(BotonIngredientesMezcla ItemMezcla, BotonIngrediente botonIngredienteItem)
    {
        if (ItemMezcla.ItemIngrediente != null)
        {
            ItemMezcla.ItemIngrediente = null;
            botonIngredienteItem.ItemLuz.Cantidad += 1;
            botonIngredienteItem.ActualizarCantidad();
        }


    }
    #endregion
}
