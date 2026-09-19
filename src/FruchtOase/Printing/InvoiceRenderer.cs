using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using FruchtOase.Configuration;
using FruchtOase.Models;

namespace FruchtOase.Printing
{
    /// <summary>
    /// Draws an invoice onto any <see cref="Graphics"/> surface: a printer, the print
    /// preview or a bitmap. All coordinates are in 1/100 inch, which is the unit
    /// printers use by default. Long invoices continue on further pages.
    /// </summary>
    public sealed class InvoiceRenderer : IDisposable
    {
        private const string FontFamily = "Arial";

        // Vertical layout, measured from the top of the printable area.
        private const float LogoSize = 95f;
        private const float LetterheadHeight = 105f;
        private const float AddressBlockTop = LetterheadHeight + 18f;
        private const float TitleTop = 280f;
        private const float TableTop = 330f;
        private const float HeaderRowHeight = 26f;
        private const float RowHeight = 22f;
        private const float CellPadding = 6f;
        private const float TotalsBlockHeight = 100f;
        private const float FooterHeight = 62f;

        private static readonly Color AccentColor = Color.FromArgb(46, 125, 50);
        private static readonly Color MutedColor = Color.FromArgb(100, 100, 100);

        private readonly Invoice _invoice;
        private readonly CompanyInfo _company;
        private readonly string _paymentTerms;
        private readonly Image _logo;
        private readonly CultureInfo _culture = Money.Culture;

        private readonly Font _titleFont = new Font(FontFamily, 24f, FontStyle.Bold);
        private readonly Font _headingFont = new Font(FontFamily, 15f, FontStyle.Bold);
        private readonly Font _recipientFont = new Font(FontFamily, 11f);
        private readonly Font _recipientBoldFont = new Font(FontFamily, 11f, FontStyle.Bold);
        private readonly Font _bodyFont = new Font(FontFamily, 10f);
        private readonly Font _boldFont = new Font(FontFamily, 10f, FontStyle.Bold);
        private readonly Font _italicFont = new Font(FontFamily, 10f, FontStyle.Italic);
        private readonly Font _detailFont = new Font(FontFamily, 9f);
        private readonly Font _smallFont = new Font(FontFamily, 8f);
        private readonly Font _tinyFont = new Font(FontFamily, 7f);

        private readonly SolidBrush _textBrush = new SolidBrush(Color.Black);
        private readonly SolidBrush _accentBrush = new SolidBrush(AccentColor);
        private readonly SolidBrush _mutedBrush = new SolidBrush(MutedColor);
        private readonly SolidBrush _headerFill = new SolidBrush(Color.FromArgb(232, 245, 233));
        private readonly SolidBrush _zebraFill = new SolidBrush(Color.FromArgb(246, 246, 246));
        private readonly Pen _accentPen = new Pen(AccentColor, 2f);
        private readonly Pen _borderPen = new Pen(Color.FromArgb(90, 90, 90), 1f);
        private readonly Pen _gridPen = new Pen(Color.FromArgb(200, 200, 200), 1f);

        private readonly StringFormat _left = CreateFormat(StringAlignment.Near, StringAlignment.Near, wrap: false);
        private readonly StringFormat _right = CreateFormat(StringAlignment.Far, StringAlignment.Near, wrap: false);
        private readonly StringFormat _wrapLeft = CreateFormat(StringAlignment.Near, StringAlignment.Near, wrap: true);
        private readonly StringFormat _cellLeft = CreateFormat(StringAlignment.Near, StringAlignment.Center, wrap: false);
        private readonly StringFormat _cellRight = CreateFormat(StringAlignment.Far, StringAlignment.Center, wrap: false);

        /// <param name="invoice">The invoice to draw.</param>
        /// <param name="company">Seller details for the letterhead and footer.</param>
        /// <param name="paymentTerms">Payment terms printed in the footer.</param>
        /// <param name="logo">Optional logo. The caller keeps ownership of the image.</param>
        public InvoiceRenderer(Invoice invoice, CompanyInfo company, string paymentTerms, Image logo)
        {
            if (invoice == null)
            {
                throw new ArgumentNullException("invoice");
            }

            if (company == null)
            {
                throw new ArgumentNullException("company");
            }

            _invoice = invoice;
            _company = company;
            _paymentTerms = paymentTerms ?? string.Empty;
            _logo = logo;
        }

        public Invoice Invoice
        {
            get { return _invoice; }
        }

        public int GetPageCount(RectangleF area)
        {
            int rowsPerPage = GetRowsPerPage(area);
            return Math.Max(1, (int)Math.Ceiling(_invoice.Lines.Count / (double)rowsPerPage));
        }

        /// <summary>Draws one page. Returns <c>true</c> if more pages follow.</summary>
        /// <param name="graphics">Target surface, in 1/100 inch units.</param>
        /// <param name="area">The printable area (usually the page's margin bounds).</param>
        /// <param name="pageIndex">Zero-based page index.</param>
        public bool DrawPage(Graphics graphics, RectangleF area, int pageIndex)
        {
            if (graphics == null)
            {
                throw new ArgumentNullException("graphics");
            }

            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            int rowsPerPage = GetRowsPerPage(area);
            int pageCount = GetPageCount(area);
            int firstLine = pageIndex * rowsPerPage;
            int lineCount = Math.Max(0, Math.Min(rowsPerPage, _invoice.Lines.Count - firstLine));
            bool isLastPage = pageIndex >= pageCount - 1;

            DrawLetterhead(graphics, area);
            DrawRecipient(graphics, area);
            DrawSellerDetails(graphics, area);
            DrawTitle(graphics, area);
            float tableBottom = DrawTable(graphics, area, firstLine, lineCount);

            if (isLastPage)
            {
                DrawTotals(graphics, area, tableBottom + 14f);
            }
            else
            {
                string next = string.Format(_culture, "Fortsetzung auf Seite {0}", pageIndex + 2);
                graphics.DrawString(next, _italicFont, _mutedBrush, new RectangleF(area.Left, tableBottom + 10f, area.Width, 20f), _right);
            }

            DrawFooter(graphics, area, pageIndex + 1, pageCount);
            return !isLastPage;
        }

        public void Dispose()
        {
            foreach (IDisposable resource in new IDisposable[]
            {
                _titleFont, _headingFont, _recipientFont, _recipientBoldFont, _bodyFont, _boldFont,
                _italicFont, _detailFont, _smallFont, _tinyFont,
                _textBrush, _accentBrush, _mutedBrush, _headerFill, _zebraFill,
                _accentPen, _borderPen, _gridPen,
                _left, _right, _wrapLeft, _cellLeft, _cellRight,
            })
            {
                resource.Dispose();
            }
        }

        private static int GetRowsPerPage(RectangleF area)
        {
            float firstRowTop = area.Top + TableTop + HeaderRowHeight;
            float lastRowBottom = area.Bottom - FooterHeight - TotalsBlockHeight;
            return Math.Max(1, (int)Math.Floor((lastRowBottom - firstRowTop) / RowHeight));
        }

        private void DrawLetterhead(Graphics g, RectangleF area)
        {
            if (_logo != null)
            {
                g.DrawImage(_logo, area.Right - LogoSize, area.Top, LogoSize, LogoSize);
            }

            float textWidth = area.Width - LogoSize - 20f;
            float y = area.Top + 4f;
            float titleHeight = _titleFont.GetHeight(g);
            g.DrawString(_company.Name, _titleFont, _accentBrush, new RectangleF(area.Left, y, textWidth, titleHeight), _left);
            y += titleHeight;

            if (!string.IsNullOrWhiteSpace(_company.LegalForm))
            {
                g.DrawString(_company.LegalForm, _bodyFont, _accentBrush, new RectangleF(area.Left + 2f, y, textWidth, 20f), _left);
                y += _bodyFont.GetHeight(g) + 1f;
            }

            if (!string.IsNullOrWhiteSpace(_company.Tagline))
            {
                g.DrawString(_company.Tagline, _italicFont, _mutedBrush, new RectangleF(area.Left + 2f, y, textWidth, 20f), _left);
            }

            float lineY = area.Top + LetterheadHeight;
            g.DrawLine(_accentPen, area.Left, lineY, area.Right, lineY);
        }

        private void DrawRecipient(Graphics g, RectangleF area)
        {
            float width = area.Width * 0.5f - 20f;
            float y = area.Top + AddressBlockTop;

            // Small return-address line above the recipient, as on German business letters.
            string senderLine = Join(" · ", _company.FullName, _company.Street, _company.City);
            g.DrawString(senderLine, _tinyFont, _mutedBrush, new RectangleF(area.Left, y, width, 14f), _left);
            y += 13f;
            g.DrawLine(_gridPen, area.Left, y, area.Left + width, y);
            y += 8f;

            g.DrawString(_invoice.CustomerName, _recipientBoldFont, _textBrush, new RectangleF(area.Left, y, width, 20f), _left);
            y += _recipientBoldFont.GetHeight(g) + 2f;

            foreach (string line in SplitLines(_invoice.CustomerAddress).Take(4))
            {
                g.DrawString(line, _recipientFont, _textBrush, new RectangleF(area.Left, y, width, 20f), _left);
                y += _recipientFont.GetHeight(g) + 1f;
            }
        }

        private void DrawSellerDetails(Graphics g, RectangleF area)
        {
            const float width = 270f;
            const float labelWidth = 64f;
            float left = area.Right - width;
            float y = area.Top + AddressBlockTop;
            float lineHeight = _detailFont.GetHeight(g) + 1.5f;

            var groups = new[]
            {
                new[] { Row(null, _company.Street), Row(null, _company.City), Row("Telefon", _company.Phone), Row("Telefax", _company.Fax) },
                new[] { Row("Bank", _company.BankName), Row("IBAN", _company.Iban), Row("BIC", _company.Bic), Row("Steuer-Nr.", _company.TaxNumber) },
            };

            bool firstGroup = true;
            foreach (var group in groups)
            {
                var rows = group.Where(row => !string.IsNullOrWhiteSpace(row.Value)).ToList();
                if (rows.Count == 0)
                {
                    continue;
                }

                if (!firstGroup)
                {
                    y += lineHeight * 0.6f;
                }

                foreach (var row in rows)
                {
                    if (row.Key == null)
                    {
                        g.DrawString(row.Value, _detailFont, _textBrush, new RectangleF(left, y, width, lineHeight), _left);
                    }
                    else
                    {
                        g.DrawString(row.Key, _detailFont, _mutedBrush, new RectangleF(left, y, labelWidth, lineHeight), _left);
                        g.DrawString(row.Value, _detailFont, _textBrush, new RectangleF(left + labelWidth, y, width - labelWidth, lineHeight), _left);
                    }

                    y += lineHeight;
                }

                firstGroup = false;
            }
        }

        private void DrawTitle(Graphics g, RectangleF area)
        {
            float y = area.Top + TitleTop;
            g.DrawString("Rechnung Nr. " + _invoice.FormattedNumber, _headingFont, _textBrush, area.Left, y);

            string date = "Datum: " + _invoice.Date.ToString("dd.MM.yyyy", _culture);
            g.DrawString(date, _boldFont, _textBrush, new RectangleF(area.Left, y + 5f, area.Width, 20f), _right);
            g.DrawString("Lieferdatum entspricht Rechnungsdatum", _tinyFont, _mutedBrush, new RectangleF(area.Left, y + 24f, area.Width, 14f), _right);
        }

        private float DrawTable(Graphics g, RectangleF area, int firstLine, int lineCount)
        {
            float top = area.Top + TableTop;
            float[] widths = GetColumnWidths(area.Width);
            bool[] alignRight = { true, true, false, true, true };

            g.FillRectangle(_headerFill, area.Left, top, area.Width, HeaderRowHeight);
            DrawCells(g, area.Left, top, HeaderRowHeight, widths, alignRight, _boldFont,
                "Kisten", "Gewicht", "Artikelbezeichnung", "Preis/kg", "Gesamt");

            float y = top + HeaderRowHeight;
            for (int i = 0; i < lineCount; i++)
            {
                InvoiceLine line = _invoice.Lines[firstLine + i];
                if (i % 2 == 1)
                {
                    g.FillRectangle(_zebraFill, area.Left, y, area.Width, RowHeight);
                }

                DrawCells(g, area.Left, y, RowHeight, widths, alignRight, _bodyFont,
                    line.Boxes > 0 ? line.Boxes.ToString(_culture) : "–",
                    Money.FormatWeight(line.TotalWeightKg) + " kg",
                    line.ProductName,
                    Money.Format(line.PricePerKg),
                    Money.Format(line.Total));

                y += RowHeight;
                if (i < lineCount - 1)
                {
                    g.DrawLine(_gridPen, area.Left, y, area.Right, y);
                }
            }

            float x = area.Left;
            for (int column = 0; column < widths.Length - 1; column++)
            {
                x += widths[column];
                g.DrawLine(_gridPen, x, top, x, y);
            }

            g.DrawLine(_borderPen, area.Left, top + HeaderRowHeight, area.Right, top + HeaderRowHeight);
            g.DrawRectangle(_borderPen, area.Left, top, area.Width, y - top);
            return y;
        }

        private void DrawTotals(Graphics g, RectangleF area, float top)
        {
            float width = Math.Min(320f, area.Width * 0.45f);
            float left = area.Right - width;
            string vatLabel = string.Format(_culture, "zzgl. {0:0.##} % MwSt.", _invoice.VatRatePercent);

            DrawTotalRow(g, left, top, width, "Summe netto", Money.Format(_invoice.NetTotal), _bodyFont);
            DrawTotalRow(g, left, top + RowHeight, width, vatLabel, Money.Format(_invoice.VatAmount), _bodyFont);

            float grossTop = top + (2 * RowHeight) + 4f;
            g.DrawLine(_borderPen, left, grossTop, area.Right, grossTop);
            DrawTotalRow(g, left, grossTop, width, "Rechnungsbetrag", Money.Format(_invoice.GrossTotal), _boldFont);
            g.DrawLine(_borderPen, left, grossTop + RowHeight, area.Right, grossTop + RowHeight);
            g.DrawLine(_borderPen, left, grossTop + RowHeight + 2.5f, area.Right, grossTop + RowHeight + 2.5f);
        }

        private void DrawTotalRow(Graphics g, float left, float top, float width, string label, string value, Font font)
        {
            float labelWidth = width * 0.58f;
            g.DrawString(label, font, _textBrush, new RectangleF(left, top, labelWidth, RowHeight), _cellRight);
            g.DrawString(value, font, _textBrush, new RectangleF(left + labelWidth, top, width - labelWidth - CellPadding, RowHeight), _cellRight);
        }

        private void DrawFooter(Graphics g, RectangleF area, int page, int pageCount)
        {
            const float pageLabelWidth = 90f;
            float top = area.Bottom - FooterHeight;
            g.DrawLine(_gridPen, area.Left, top, area.Right, top);

            var lines = new List<string>();
            if (!string.IsNullOrWhiteSpace(_paymentTerms))
            {
                lines.Add(_paymentTerms);
            }

            string management = string.IsNullOrWhiteSpace(_company.ManagingDirector) ? null : "Geschäftsführung: " + _company.ManagingDirector;
            string legal = Join(" · ", _company.RegisterEntry, management);
            if (legal.Length > 0)
            {
                lines.Add(legal);
            }

            var textArea = new RectangleF(area.Left, top + 6f, area.Width - pageLabelWidth, FooterHeight - 6f);
            g.DrawString(string.Join(Environment.NewLine, lines), _smallFont, _mutedBrush, textArea, _wrapLeft);

            string pageLabel = string.Format(_culture, "Seite {0} von {1}", page, pageCount);
            g.DrawString(pageLabel, _smallFont, _mutedBrush, new RectangleF(area.Right - pageLabelWidth, top + 6f, pageLabelWidth, 16f), _right);
        }

        private void DrawCells(Graphics g, float left, float top, float height, float[] widths, bool[] alignRight, Font font, params string[] texts)
        {
            float x = left;
            for (int column = 0; column < widths.Length; column++)
            {
                var cell = new RectangleF(x + CellPadding, top, widths[column] - (2 * CellPadding), height);
                g.DrawString(texts[column], font, _textBrush, cell, alignRight[column] ? _cellRight : _cellLeft);
                x += widths[column];
            }
        }

        /// <summary>Boxes, weight, product (takes the rest), price per kg, total.</summary>
        private static float[] GetColumnWidths(float totalWidth)
        {
            float boxes = totalWidth * 0.09f;
            float weight = totalWidth * 0.14f;
            float price = totalWidth * 0.15f;
            float total = totalWidth * 0.16f;
            return new[] { boxes, weight, totalWidth - boxes - weight - price - total, price, total };
        }

        private static KeyValuePair<string, string> Row(string label, string value)
        {
            return new KeyValuePair<string, string>(label, value);
        }

        private static IEnumerable<string> SplitLines(string text)
        {
            return (text ?? string.Empty)
                .Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None)
                .Select(line => line.Trim())
                .Where(line => line.Length > 0);
        }

        private static string Join(string separator, params string[] parts)
        {
            return string.Join(separator, parts.Where(part => !string.IsNullOrWhiteSpace(part)));
        }

        private static StringFormat CreateFormat(StringAlignment horizontal, StringAlignment vertical, bool wrap)
        {
            var format = new StringFormat
            {
                Alignment = horizontal,
                LineAlignment = vertical,
                Trimming = StringTrimming.EllipsisCharacter,
            };

            if (!wrap)
            {
                format.FormatFlags |= StringFormatFlags.NoWrap;
            }

            return format;
        }
    }
}
