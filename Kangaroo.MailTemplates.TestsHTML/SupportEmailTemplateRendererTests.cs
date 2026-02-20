using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kangaroo.MailTemplates.Models;
using Kangaroo.MailTemplates.Services;

namespace Kangaroo.MailTemplates.TestsHTML
{
    [TestClass]
    public class SupportEmailTemplateRendererTests
    {
        [TestMethod]
        public void Render_ShouldGenerateHtmlWithExpectedData()
        {
            var model = new SupportEmailModel
            {
                CustomerName = "Cliente Prueba",
                CustomerId = "C123",
                AddressId = "A456",
                TerritoryId = 10,
                RequesterName = "Luis",
                RequesterEmployeeId = 999
            };

            var renderer = new SupportEmailTemplateRenderer();

            var html = renderer.Render(model);

            Directory.CreateDirectory(@"C:\temp");
            File.WriteAllText(@"C:\temp\cotizacion.html", html);

            Assert.IsFalse(string.IsNullOrWhiteSpace(html));

            Assert.IsTrue(html.Contains("<!DOCTYPE html>"));
            Assert.IsTrue(html.Contains("<html"));
            Assert.IsTrue(html.Contains("COTIZACIÓN"));

            Assert.IsTrue(html.Contains("Fecha:"));
            Assert.IsTrue(html.Contains("N. de cotización:"));

            Assert.IsTrue(html.Contains("Nombre: Cliente Prueba"));
            Assert.IsTrue(html.Contains("N. de cotización: C123"));
            Assert.IsTrue(html.Contains("Dirección: A456"));

            Assert.IsTrue(html.Contains("Correo: Luis"));
            Assert.IsTrue(html.Contains("Teléfono: 999"));
        }
    }
}
