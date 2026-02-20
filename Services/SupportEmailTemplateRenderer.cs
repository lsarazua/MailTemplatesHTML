using Kangaroo.MailTemplates.Models;
using System;

namespace Kangaroo.MailTemplates.Services
{
    public class SupportEmailTemplateRenderer
    {
        public string Render(SupportEmailModel model)
        {
            var template = @"
<!DOCTYPE html>
<html lang=""es"">
<head>
<meta charset=""UTF-8"">
<title>Cotización</title>

<style>
    body {
        font-family: Arial, Helvetica, sans-serif;
        margin: 40px;
        color: #333;
    }

    .header {
        display: grid;
        grid-template-columns: 1fr auto 1fr;
        align-items: start;
        margin-bottom: 30px;
    }

    .header-center { text-align: center; }

    .header-center img {
        width: 180px;
        height: auto;
        display: inline-block;
    }

    .doc-title {
        margin-top: 10px;
        font-size: 22px;
        font-weight: bold;
        letter-spacing: 1px;
        color: #1C1E21;
    }

    .header-right {
        justify-self: end;
        text-align: right;
        font-size: 14px;
        color: #4A4D4F;
        line-height: 1.6;
    }

    .info {
        margin-bottom: 25px;
        font-size: 14px;
        color: #4A4D4F;
    }

    .info p { margin: 4px 0; }

    .mensaje {
        margin: 25px 0;
        font-size: 14px;
    }

    table {
        width: 100%;
        border-collapse: collapse;
        font-size: 13px;
        margin-bottom: 10px;
    }

    thead { background: #000; color: #fff; }

    th, td {
        border: 1px solid #000;
        padding: 6px;
        text-align: center;
        vertical-align: middle;
    }

    th:nth-child(2), td:nth-child(2) { text-align: left; }

    .tot-label {
        font-weight: bold;
        background: #fff;
        text-align: center;
    }

    .tot-value {
        background: #fff;
        text-align: right;
        padding-right: 10px;
        white-space: nowrap;
    }

    .section {
        margin-top: 35px;
        font-size: 14px;
        color: #4A4D4F;
    }

    .section h3 {
        margin-bottom: 8px;
        font-size: 14px;
    }

    .section ul {
        padding-left: 18px;
        margin: 0;
    }

    .footer {
        margin-top: 50px;
        display: flex;
        justify-content: space-between;
        align-items: flex-end;
        font-size: 13px;
        color: #4A4D4F;
    }

    .footer img {
        height: 70px;
        width: auto;
    }
</style>
</head>

<body>

<div class=""header"">
    <div></div>

    <div class=""header-center"">
        <img src=""https://www.kangaroocrm.net/KangarooCrm/Logo_AllianceSFA.png"" alt=""Alliance"" />
        <div class=""doc-title"">COTIZACIÓN</div>
    </div>

    <div class=""header-right"">
        <div>Fecha: {{FECHA}}</div>
        <div>N. de cotización: {{NUM_COTIZACION}}</div>
    </div>
</div>

<div class=""info"">
    <p><strong>Cotización para:</strong></p>
    <p>Nombre: {{CLIENTE}}</p>
    <p>Dirección: {{DIRECCION}}</p>
    <p>Correo: {{CORREO}}</p>
    <p>Teléfono: {{TELEFONO}}</p>
</div>

<div class=""mensaje"">
    Gracias por solicitar esta cotización. Quedamos atentos a cualquier duda o comentario y será un gusto atenderle si el producto es de su interés.
</div>

<table>
    <thead>
        <tr>
            <th>Num.</th>
            <th>Producto</th>
            <th>Cant.</th>
            <th>Und.</th>
            <th>Precio Unit.</th>
            <th>Descuento(%)</th>
            <th>Precio Dcto.</th>
            <th>Sub total</th>
        </tr>
    </thead>
    <tbody>
        {{ROWS}}

        <!-- TOTALES ALINEADOS A LA DERECHA (MISMA TABLA) -->
        <tr>
            <td colspan=""6"" style=""border:0;""></td>
            <td class=""tot-label"">IVA</td>
            <td class=""tot-value"">{{IVA}}</td>
        </tr>
        <tr>
            <td colspan=""6"" style=""border:0;""></td>
            <td class=""tot-label"">Total:</td>
            <td class=""tot-value"">{{TOTAL}}</td>
        </tr>
    </tbody>
</table>

<div class=""section"">
    <h3>Término y condiciones:</h3>
    <ul>
        <li>La presente cotización tiene una vigencia de 15 días naturales a partir de su fecha de emisión.</li>
        <li>Los precios están sujetos a cambios sin previo aviso y a disponibilidad de inventario.</li>
        <li>El pedido se considerará confirmado una vez recibido el pago o anticipo correspondiente.</li>
    </ul>
</div>

<div class=""section"">
    <h3>Formas de pago:</h3>
    <p>
        Para abonar a esta cotización o pagar al valor total de la misma, realice su pago en la cuenta:<br>
        <strong>BANCO</strong><br>
        #000000000000<br>
        Envíe el comprobante de pago al correo: correodeenvio@kangaroo.mx
    </p>
</div>

<div class=""footer"">
    <div>
        <strong>Farmacia Telefónica Peninsular</strong><br>
        Dirección: Calle 7 No. 532 x 22 y 24 Local 1<br>
        Col. Maya CP 97134, Mérida Yuc.<br>
        Correo: contacto@ftppeninsular.com<br>
        Teléfono: (999) 196 0407
    </div>

    <div>
        <img src=""https://www.kangaroocrm.net/kangaroocrm/LOGO_KANGAROO_CRM.PNG"" alt=""Kangaroo"" />
    </div>
</div>

</body>
</html>";

            var rows = "";
            for (int i = 1; i <= 10; i++)
            {
                rows += $@"
<tr>
    <td>{i}</td>
    <td>Producto #{i}</td>
    <td>000</td>
    <td>000</td>
    <td>$00.000</td>
    <td>% 000</td>
    <td>$00.000</td>
    <td>$00.000</td>
</tr>";
            }

            template = template
                .Replace("{{FECHA}}", DateTime.Now.ToString("dd/MM/yyyy"))
                .Replace("{{NUM_COTIZACION}}", model.CustomerId ?? "")
                .Replace("{{CLIENTE}}", model.CustomerName ?? "")
                .Replace("{{DIRECCION}}", model.AddressId ?? "")
                .Replace("{{CORREO}}", model.RequesterName ?? "")
                .Replace("{{TELEFONO}}", model.RequesterEmployeeId.ToString())
                .Replace("{{ROWS}}", rows)
                .Replace("{{IVA}}", "$00.000")
                .Replace("{{TOTAL}}", "$00.000");

            return template;
        }
    }
}
