using Act1.Models;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System;
using System.Collections.Generic;
using System.IO;


namespace Act1.Paginas
{
    public partial class VistaReportes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                gvData.DataSource = ObtenerDatos();
                gvData.DataBind();
            }
        }

        private List<Persona> ObtenerDatos()
        {
            return new List<Persona>
            {
                new Persona { Id = 1, Name = "Jeremy", Age = 26 },
                new Persona { Id = 2, Name = "Allen", Age = 20 },
                new Persona { Id = 3, Name = "Bryan", Age = 22 }
            };
        }

        protected void btnGenerarPDF_Click(object sender, EventArgs e)
        {
            var data = ObtenerDatos();

            string carpeta = Server.MapPath("~/Reportes/");
            if (!Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            string ruta = Path.Combine(carpeta, "GeneratedReport.pdf");

            using (var writer = new PdfWriter(ruta))
            using (var pdf = new PdfDocument(writer))
            using (var documento = new Document(pdf))
            {
                documento.Add(new Paragraph("Reporte de Personas"));
                documento.Add(new Paragraph(" "));

                foreach (var person in data)
                {
                    documento.Add(new Paragraph("ID: " + person.Id));
                    documento.Add(new Paragraph("Nombre: " + person.Name));
                    documento.Add(new Paragraph("Edad: " + person.Age));
                    documento.Add(new Paragraph("-----------------------------------------"));
                }
            }

            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AppendHeader("Content-Disposition", "attachment; filename=Reporte.pdf");
            Response.TransmitFile(ruta);
            Response.Flush();
            Response.End();
        }
    }
}