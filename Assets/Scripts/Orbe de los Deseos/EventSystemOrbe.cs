using ItemsOrbeDeseos;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EventSystemOrbe : MonoBehaviour
{
	#region Campos Privados:
	[SerializeField] private UIControlerOrbe _uiOrbe;
    [SerializeField] private CopiasItems _copiandoItems;
    [SerializeField] private SitemaOrbe _mezclaIngredientes;
    [SerializeField] private SistemaDeMezcla _sistemaDeMezcla;
    #endregion

    #region Métodos Básicos:
    private void Start()
    {
        CopiandoItemsEInicializando();
        SubscripcionesAEventos();
    }
    #endregion

    #region Métodos Privados:
    private void CopiandoItemsEInicializando()
    {
        _copiandoItems.CopiandoItemsLuces(_copiandoItems._lucesPartida);
        _uiOrbe.BotonesIngredientes(_copiandoItems._lucesPartida);
        _copiandoItems.CopiandoItemsInventario(_copiandoItems.ItemsTotalesPartida);
        _sistemaDeMezcla.TomamosItemsTotales(_copiandoItems.ItemsTotalesPartida);

    }
    private void SubscripcionesAEventos()
	{
		_uiOrbe.AñadesIngredienteALaOrbe += (luz, botonLuz, arrayBotones) => AñadesIngredienteOrbe(luz, botonLuz, arrayBotones);
        _mezclaIngredientes.DevuelvesIngredienteMezcla += (ItemMezcla, botonIngredienteItem) => DevuelvoIngredienteMezcla(ItemMezcla, botonIngredienteItem);
        _uiOrbe.AlPulsarbotonMezcla += (botonIngrediente1, botonIngrediente2, botonMezcla) => MezclamosIngredientes(botonIngrediente1, botonIngrediente2, botonMezcla);
        _sistemaDeMezcla.ItemGenerado += (item) => AlGenerarItem(item);
    }

    private void AñadesIngredienteOrbe(ItemLuces luz, BotonIngrediente botonLuz, BotonIngredientesMezcla[]arrayBotones )
	{
        _mezclaIngredientes.AñadoIngredienteALaOrbe(luz, botonLuz, arrayBotones);
    }

    private void DevuelvoIngredienteMezcla(BotonIngredientesMezcla ItemMezcla, BotonIngrediente botonIngredienteItem)
    {
        _mezclaIngredientes.DevuelvoIngrediente(ItemMezcla, botonIngredienteItem);
    }

    private void MezclamosIngredientes(BotonIngredientesMezcla botonIngrediente1, BotonIngredientesMezcla botonIngrediente2, BotonMezclar botonMezcla)
    {
        ItemLuces[] _arrayLuces = new ItemLuces[2];
        if (botonIngrediente1.ItemIngrediente != null && botonIngrediente2.ItemIngrediente != null)
        {
            _arrayLuces[0] = botonIngrediente1.ItemIngrediente;
            _arrayLuces[1] = botonIngrediente2.ItemIngrediente;
            _mezclaIngredientes.TomamosIngredientes(_arrayLuces);
            _sistemaDeMezcla.MidiendoDificultadActual(_arrayLuces);
            botonIngrediente1.ItemIngrediente = null;
            botonIngrediente2.ItemIngrediente = null;
        }
    }

    private void AlGenerarItem(ItemsInventario itemGenerado)
    {
        _uiOrbe.CreandoBotonesInventario(itemGenerado);
    }

    #endregion
}
