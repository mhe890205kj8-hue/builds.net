using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BuildsNet.Tests;

[TestClass]
public class SaludoTests
{
    [TestMethod]
    [DataRow(null, "¡Hola, mundo!")]
    [DataRow(" ", "¡Hola, mundo!")]
    [DataRow("Ada", "¡Hola, Ada!")]
    [DataRow(" Ada ", "¡Hola, Ada!")]
    public void Crear_DevuelveElSaludoEsperado(string? nombre, string esperado)
    {
        Assert.AreEqual(esperado, Saludo.Crear(nombre));
    }
}
