using ItemsOrbeDeseos;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EventSystemOrbe : MonoBehaviour
{
    #region Campos Privados:
    [SerializeField] private UIControlerOrbe _uiOrbe;
    [SerializeField] private CopiasItems _copiandoItems;
    [SerializeField] private SitemaOrbe _mezclaIngredientes;
    [SerializeField] private SistemaDeMezcla _sistemaDeMezcla;
    [SerializeField] private Jugador _jugador;

    private bool _inventarioCompleto;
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
        _jugador.GestionandoEnergia(100);
        _uiOrbe.ActualizandoEnergiaYMonedasJugador(_jugador.EnergiaJugador, _jugador.Monedas);
    }
    private void SubscripcionesAEventos()
	{
		_uiOrbe.AñadesIngredienteALaOrbe += (luz, botonLuz, arrayBotones) => AñadesIngredienteOrbe(luz, botonLuz, arrayBotones);
        _mezclaIngredientes.DevuelvesIngredienteMezcla += (ItemMezcla, botonIngredienteItem) => DevuelvoIngredienteMezcla(ItemMezcla, botonIngredienteItem);
        _uiOrbe.AlPulsarbotonMezcla += (botonIngrediente1, botonIngrediente2, botonMezcla, arrayInventario) => MezclamosIngredientes(botonIngrediente1, botonIngrediente2, botonMezcla, arrayInventario);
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

    private void MezclamosIngredientes(BotonIngredientesMezcla botonIngrediente1, BotonIngredientesMezcla botonIngrediente2, BotonMezclar botonMezcla, BotonItemInventario[] arrayInventario)
    {
        if(_jugador.EnergiaJugador >= 10)
        {
            ComprobarInventario(arrayInventario);
            if (_inventarioCompleto == false)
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
                    _jugador.EnergiaJugador -= 10;
                    _uiOrbe.ActualizandoEnergiaYMonedasJugador(_jugador.EnergiaJugador, _jugador.Monedas);
                }
            } else Debug.Log("Tu inventario está completo");


        } else Debug.Log("No tienes energía suficiente");
    }

    private void ComprobarInventario(BotonItemInventario[] arrayAComprobar)
    {
        _inventarioCompleto = Array.TrueForAll(arrayAComprobar, boton => boton != null);
    }

    private void AlGenerarItem(ItemsInventario itemGenerado)
    {
        _uiOrbe.CreandoBotonesInventario(itemGenerado);
    }

    #endregion
}
