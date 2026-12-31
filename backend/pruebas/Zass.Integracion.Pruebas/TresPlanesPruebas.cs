using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Zass.Infraestructura.Datos.Repositorios;

namespace Zass.Integracion.Pruebas;

/// <summary>
/// Decisión de Pablo del 30-dic-2026: un solo plan pagado, el Profesional a $5.990, y el
/// Fundador a $3.990 con todo lo del Profesional. El Esencial se retiró (aparecer es gratis) y
/// el Equipo ($24.990) sigue inactivo. Contra la base real, después de la migración
/// PreciosDeDiciembre. Los precios van escritos a mano: son lo que se cobra de verdad.
///
/// Ninguna de estas pruebas escribe en la base.
/// </summary>
public class TresPlanesPruebas : IAsyncLifetime
{
    private readonly Aplicacion _app = new();
    private HttpClient _cliente = null!;

    public Task InitializeAsync()
    {
        _cliente = _app.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost"),
        });
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _cliente.Dispose();
        await _app.DisposeAsync();
    }

    private async Task<List<JsonElement>> PlanesPublicadosAsync()
    {
        var respuesta = await _cliente.GetAsync("/api/planes");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonDocument>();
        return cuerpo!.RootElement.GetProperty("planes").EnumerateArray().ToList();
    }

    private static JsonElement Plan(List<JsonElement> planes, string codigo) =>
        planes.Single(p => p.GetProperty("codigo").GetString() == codigo);

    // ------------------------------------------------------------ lo que ve /planes

    [Fact]
    public async Task P1_la_pagina_de_planes_trae_el_Profesional_y_NO_el_Equipo()
    {
        var planes = await PlanesPublicadosAsync();

        var profesional = Plan(planes, "profesional");
        Assert.Equal(5990, profesional.GetProperty("precioMensual").GetInt32());
        Assert.Equal(15, profesional.GetProperty("maxServicios").GetInt32());
        Assert.Equal(3, profesional.GetProperty("maxTarjetas").GetInt32());
        Assert.Equal(12, profesional.GetProperty("maxFotosTrabajos").GetInt32());
        Assert.True(profesional.GetProperty("permiteEstadisticas").GetBoolean());
        Assert.True(profesional.GetProperty("verificacionPrioritaria").GetBoolean());

        // El Equipo está «próximamente»: si saliera aquí, alguien podría intentar contratarlo.
        Assert.DoesNotContain(planes, p => p.GetProperty("codigo").GetString() == "equipo");
    }

    /// <summary>Retirado del catálogo Y del cobro. La fila queda: los pagos viejos la nombran.</summary>
    [Fact]
    public async Task P1b_el_Esencial_ya_no_se_ofrece_ni_se_puede_contratar()
    {
        Assert.DoesNotContain(await PlanesPublicadosAsync(),
            p => p.GetProperty("codigo").GetString() == "mensual");

        using var ctx = ContextoDePrueba.Crear();
        Assert.Null(await new RepositorioSuscripcionesEfCore(ctx).PlanPorCodigoAsync("mensual"));
        Assert.True(await ctx.Planes.AnyAsync(p => p.Codigo == "mensual"));
    }

    // ------------------------------------------- lo que se puede contratar, en la base

    [Fact]
    public async Task P2_el_Equipo_no_se_puede_contratar_porque_el_cobro_no_lo_encuentra()
    {
        // El cobro (ServicioCobros.CalcularAsync) busca el plan con PlanPorCodigoAsync, que
        // solo devuelve planes activos. Si esto devolviera el Equipo, se podría pagar algo
        // que todavía no existe.
        using var ctx = ContextoDePrueba.Crear();
        var repo = new RepositorioSuscripcionesEfCore(ctx);

        Assert.Null(await repo.PlanPorCodigoAsync("equipo"));

        var profesional = await repo.PlanPorCodigoAsync("profesional");
        Assert.NotNull(profesional);
        Assert.Equal(5990, profesional!.PrecioMensual);

        // Y el Equipo sí existe en el catálogo, con sus datos, listo para cuando se abra.
        var equipo = await ctx.Planes.SingleAsync(p => p.Codigo == "equipo");
        Assert.False(equipo.Activo);
        Assert.Equal(24990, equipo.PrecioMensual);
        Assert.Equal(10, equipo.MaxTarjetas);
    }

    [Fact]
    public async Task P4_el_Fundador_tiene_todo_lo_del_Profesional_salvo_el_precio()
    {
        using var ctx = ContextoDePrueba.Crear();
        var fundador = await ctx.Planes.SingleAsync(p => p.Codigo == "fundador");
        var profesional = await ctx.Planes.SingleAsync(p => p.Codigo == "profesional");

        Assert.Equal(3990, fundador.PrecioMensual);
        Assert.Equal(profesional.MaxServicios, fundador.MaxServicios);
        Assert.Equal(profesional.MaxTarjetas, fundador.MaxTarjetas);
        Assert.Equal(profesional.MaxFotosTrabajos, fundador.MaxFotosTrabajos);
        Assert.Equal(profesional.PermiteEstadisticas, fundador.PermiteEstadisticas);
        Assert.Equal(profesional.VerificacionPrioritaria, fundador.VerificacionPrioritaria);
        Assert.True(fundador.VerificacionPrioritaria);
    }
}
