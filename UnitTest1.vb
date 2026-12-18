<TestClass()>
Public Class UnitTest1

    <TestMethod()>
    Public Sub TestMethod1()

        Dim a As Integer = 10
        Dim b As Integer = 20

        Dim result As Integer = a + b

        Assert.AreEqual(30, result)

    End Sub

End Class