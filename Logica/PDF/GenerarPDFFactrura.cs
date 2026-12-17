using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using System.Text;
using System.IO;
using System.Windows.Forms;
using DTO.ObjetosDTO;
using System;

namespace Logica.PDF
{
    public class GenerarPDFFactrura
    {
        private static string GetMetodoPago(int metodoPago)
        {
            switch (metodoPago)
            {
                case 1:
                    return "Efectivo";
                case 2:
                    return "Tarjeta";
                case 3:
                    return "Transferencia";
                default:
                    return "No especificado";
            }
        }

        private static string GetEstadoFactura(int estado)
        {
            switch (estado)
            {
                case 1:
                    return "Pagada";
                case 2:
                    return "Pendiente";
                case 3:
                    return "Cancelada";
                default:
                    return "No especificado";
            }
        }

        private static string GetTipoServicio(int tipo)
        {
            switch (tipo)
            {
                case 0:
                    return "Parking";
                case 1:
                    return "Lavado";
                case 2:
                    return "Alineación";
                case 3:
                    return "Balanceo";
                case 5:
                    return "Venta Neumático";
                default:
                    return "Servicio No Especificado";
            }
        }

        private string GenerateHtmlTemplate(FacturaDTO factura)
        {
            var itemsHtml = new StringBuilder();

            foreach (var item in factura.ElementosFacturaDTO)
            {
                // Verificar si el tipo de servicio es 5 (Venta Neumático)
                bool esCobroEnDolares = item.TipoServicio == 5;
                string simboloMoneda = esCobroEnDolares ? "USD $" : "$";

                // Calcular el total por cada elemento
                var totalItem = item.PrecioServicio * item.CantidadComprada;

                itemsHtml.Append($@"
            <tr>
                <td style='text-align: center;'>{item.CantidadComprada}</td>
                <td>{GetTipoServicio(item.TipoServicio)}</td>
                <td style='text-align: right;'>{simboloMoneda}{item.PrecioServicio:N2}</td>
                <td style='text-align: right;'>{simboloMoneda}{totalItem:N2}</td>
            </tr>");
            }

            var subtotal = (int)(factura.PrecioTotal / 1.21); // Calculamos el subtotal desde el total con IVA
            var iva = factura.PrecioTotal - subtotal;
            string simboloTotalMoneda = factura.ElementosFacturaDTO.Exists(e => e.TipoServicio == 5) ? "USD $" : "$";

            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{
            font-family: Arial, sans-serif;
            margin: 20px;
        }}
        .header {{
            text-align: center;
            margin-bottom: 30px;
        }}
        .factura-title {{
            font-size: 24px;
            color: #2b579a;
            font-weight: bold;
        }}
        .info-block {{
            margin: 20px 0;
            padding: 10px;
            background-color: #f8f9fa;
        }}
        .cliente-info {{
            margin-bottom: 20px;
        }}
        table {{
            width: 100%;
            border-collapse: collapse;
            margin: 20px 0;
        }}
        th {{
            background-color: #2b579a;
            color: white;
            padding: 10px;
        }}
        td {{
            padding: 8px;
            border-bottom: 1px solid #ddd;
        }}
        .totales {{
            width: 100%;
            margin-top: 20px;
        }}
        .estado-factura {{
            font-size: 18px;
            color: #2b579a;
            margin: 10px 0;
        }}
        .totales-container {{
            width: 100%;
        }}
        .totales-row {{
            display: flex;
            justify-content: flex-end;
            margin: 5px 0;
        }}
        .totales-label {{
            margin-right: 50px;
        }}
        .totales-value {{
            width: 100px;
            text-align: right;
        }}
    </style>
</head>
<body>
    <div class='header'>
        <div class='factura-title'>FACTURA</div>
        <div>Nº: {factura.NumFactura}</div>
    </div>

    <div class='info-block'>
        <div class='estado-factura'>Estado: {GetEstadoFactura(factura.EstadoFactura)}</div>
        <div>Fecha: {factura.FechaHoraIngreso:dd/MM/yyyy HH:mm}</div>
        <div>Método de Pago: {GetMetodoPago(factura.MetodoDePago)}</div>
    </div>

    <div class='cliente-info'>
        <h3>DATOS DEL CLIENTE</h3>
        <div>Nombre: {factura.Nombre} {factura.Apellido}</div>
        <div>Matrícula: {factura.Matricula}</div>
    </div>

    <table>
        <thead>
            <tr>
                <th style='text-align: center;'>CANTIDAD</th>
                <th style='text-align: left;'>DESCRIPCIÓN</th>
                <th style='text-align: right;'>PRECIO UNITARIO</th>
                <th style='text-align: right;'>IMPORTE</th>
            </tr>
        </thead>
        <tbody>
            {itemsHtml}
        </tbody>
    </table>

    <div class='totales-container'>
        <div class='totales-row'>
            <span class='totales-label'>Subtotal:</span>
            <span class='totales-value'>{simboloTotalMoneda}{subtotal:N2}</span>
        </div>
        <div class='totales-row'>
            <span class='totales-label'>IVA (21%):</span>
            <span class='totales-value'>{simboloTotalMoneda}{iva:N2}</span>
        </div>
        <div class='totales-row'>
            <span class='totales-label'><strong>TOTAL:</strong></span>
            <span class='totales-value'><strong>{simboloTotalMoneda}{factura.PrecioTotal:N2}</strong></span>
        </div>
    </div>
</body>
</html>";
        }


        public bool GenerarFacturaPDF(FacturaDTO factura)
        {
            try
            {
                // Generar el contenido HTML de la factura
                string htmlContent = GenerateHtmlTemplate(factura);

                // Abrir el diálogo para seleccionar la ruta donde guardar el PDF
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
                    saveFileDialog.Title = "Guardar Factura como PDF";
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = saveFileDialog.FileName;

                        // Crear el documento PDF
                        using (FileStream stream = new FileStream(filePath, FileMode.Create))
                        {
                            Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
                            PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);

                            pdfDoc.Open();
                            using (StringReader sr = new StringReader(htmlContent))
                            {
                                XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
                            }
                            pdfDoc.Close();
                        }

                        MessageBox.Show("Factura generada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar la factura: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }
    }
}
