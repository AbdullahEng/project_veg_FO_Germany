using System;
using System.Drawing.Printing;

namespace FruchtOase.Printing
{
    /// <summary>
    /// Print job for one invoice. Remembers whether it really went to a printer
    /// (as opposed to only being shown in the preview), so the invoice number is
    /// only used up by invoices that were actually printed.
    /// </summary>
    public sealed class InvoicePrintDocument : PrintDocument
    {
        private readonly InvoiceRenderer _renderer;
        private int _pageIndex;

        /// <param name="renderer">Draws the pages. Disposed together with this document.</param>
        public InvoicePrintDocument(InvoiceRenderer renderer)
        {
            if (renderer == null)
            {
                throw new ArgumentNullException("renderer");
            }

            _renderer = renderer;
            DocumentName = "Rechnung " + renderer.Invoice.FormattedNumber;
            DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
        }

        /// <summary>True once the invoice was sent to a printer (or a PDF printer).</summary>
        public bool WasPrinted { get; private set; }

        protected override void OnBeginPrint(PrintEventArgs e)
        {
            base.OnBeginPrint(e);
            _pageIndex = 0;
        }

        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);
            e.HasMorePages = _renderer.DrawPage(e.Graphics, e.MarginBounds, _pageIndex);
            _pageIndex++;
        }

        protected override void OnEndPrint(PrintEventArgs e)
        {
            base.OnEndPrint(e);
            if (!e.Cancel && e.PrintAction != PrintAction.PrintToPreview)
            {
                WasPrinted = true;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _renderer.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
