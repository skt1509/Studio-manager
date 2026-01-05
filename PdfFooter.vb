Imports iTextSharp.text
Imports iTextSharp.text.pdf

Public Class PdfFooter
    Inherits PdfPageEventHelper

    Public Overrides Sub OnEndPage(
        writer As PdfWriter,
        document As Document
    )

        Dim cb As PdfContentByte = writer.DirectContent

        ' ===============================
        ' SEPARATOR LINE ABOVE FOOTER
        ' ===============================
        cb.SetLineWidth(0.5F)
        cb.SetColorStroke(BaseColor.LIGHT_GRAY)
        cb.MoveTo(document.Left, document.Bottom + 20)
        cb.LineTo(document.Right, document.Bottom + 20)
        cb.Stroke()

        ' ===============================
        ' FOOTER TEXT
        ' ===============================
        Dim footerFont = FontFactory.GetFont(
            FontFactory.HELVETICA,
            9,
            BaseColor.GRAY
        )

        Dim footerText As New Phrase(
            "Phone: 9403606545 / 9130355196    |    Email: isometrix3d@gmail.com",
            footerFont
        )

        ColumnText.ShowTextAligned(
            cb,
            Element.ALIGN_CENTER,
            footerText,
            (document.Left + document.Right) / 2,
            document.Bottom + 5,
            0
        )

        ' ===============================
        ' PAGE NUMBER
        ' ===============================
        Dim pageText As New Phrase(
            "Page " & writer.PageNumber,
            footerFont
        )

        ColumnText.ShowTextAligned(
            cb,
            Element.ALIGN_RIGHT,
            pageText,
            document.Right,
            document.Bottom + 5,
            0
        )

    End Sub

End Class
