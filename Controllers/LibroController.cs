using Microsoft.AspNetCore.Mvc;
using BibliotecaMVC.Data;
using BibliotecaMVC.Models;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

namespace BibliotecaMVC.Controllers
{
    public class LibroController : Controller
    {
        private readonly BibliotecaContext context;


        public LibroController(BibliotecaContext context)
        {
            this.context = context;
        }


        public IActionResult Crear()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Crear(Libro libro)
        {
            libro.Estado = true;

            context.Libros.Add(libro);
            context.SaveChanges();

            return RedirectToAction("Index");
        }


        public IActionResult Index(string codigoLibro, bool Estado)
        {
    
            if (string.IsNullOrWhiteSpace(codigoLibro))
            {
                return View(new List<Libro>());
            }

            var libros = context.Libros.Where(l => l.CodigoLibro == codigoLibro && l.Estado == true).ToList();
            
            ViewData["BusquedaRealizada"] = true;

            return View(libros);
        }


        public IActionResult Editar(int id)
        {
            var libro = context.Libros.Find(id);

            if (libro == null || libro.Estado == false)
                return NotFound();

            return View(libro);
        }


        [HttpPost]
        public IActionResult Editar(Libro libro)
        {
            var libroExistente = context.Libros.Find(libro.IdLibro);

            if (libroExistente == null)
                return NotFound();

            libroExistente.Titulo = libro.Titulo;
            libroExistente.AnioPublicacion = libro.AnioPublicacion;
            libroExistente.Stock = libro.Stock;
            libroExistente.Estado = libro.Estado;

            context.SaveChanges();
            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            var libro = context.Libros.Find(id);

            if (libro != null)
            {
                libro.Estado = false;
                context.SaveChanges();
            }

            return RedirectToAction("Index");
        }


        public IActionResult DescargarPDF()
        {
            var libros = context.Libros.Where(l => l.Estado == true).ToList();

            using var stream = new MemoryStream();
            var writer = new PdfWriter(stream);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            
            document.Add(new Paragraph("Lista de Libros Activos").SetFontSize(18));

            var tabla = new Table(5);
            tabla.AddHeaderCell("Código");
            tabla.AddHeaderCell("Título");
            tabla.AddHeaderCell("Año");
            tabla.AddHeaderCell("Stock");
            tabla.AddHeaderCell("Fecha Registro");

            foreach (var libro in libros)
            {
                tabla.AddCell(libro.CodigoLibro);
                tabla.AddCell(libro.Titulo);
                tabla.AddCell(libro.AnioPublicacion.ToString() ?? "N/A");
                tabla.AddCell(libro.Stock.ToString());
                tabla.AddCell(libro.RegistroFecha.ToString("dd/MM/yyyy"));
            }

            document.Add(tabla);
            document.Close();

            return File(stream.ToArray(), "application/pdf", "libros-activos.pdf");
        }
    }
}