Public Class Form1
    Private Sub txtInput_TextChanged(sender As Object, e As EventArgs) Handles txtInput.TextChanged
        Dim products As New List(Of (Name As String, Price As Decimal)) From {
          ("Soap", 50),
          ("Shampoo", 120),
          ("Toothpaste", 80),
          ("Soap", 50),
          ("Comb", 40),
          ("Lotion", 95),
          ("Shampoo", 120)
      }

        Dim affordableProducts = products.
            Distinct().
            Where(Function(p) p.Price < 100).
            OrderBy(Function(p) p.Name)

        Console.WriteLine("Affordable and unique products below ₱100:")
        For Each product In affordableProducts
            Console.WriteLine($"{product.Name} - ₱{product.Price}")
        Next
    End Sub
End Class
