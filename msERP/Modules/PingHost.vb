Imports System.Text
Imports System.Net
Imports System.Net.NetworkInformation
Imports System.ComponentModel
Imports System.Threading

Public Class PingHost

    Public Shared Sub Main(ByVal args As String())

        If args.Length = 0 Then
            Throw New ArgumentException("Ping needs a host or IP Address.")
        End If

        Dim who As String = args(0)
        Dim waiter As New AutoResetEvent(False)

        Dim pingSender As New Ping()

        ' When the PingCompleted event is raised,
        ' the PingCompletedCallback method is called.
        AddHandler pingSender.PingCompleted, New PingCompletedEventHandler(AddressOf PingCompletedCallback)

        ' Create a buffer of 32 bytes of data to be transmitted.
        Dim data As String = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"
        Dim buffer As Byte() = Encoding.ASCII.GetBytes(data)

        ' Wait 12 seconds for a reply.
        Dim timeout As Integer = 12000

        ' Set options for transmission:
        ' The data can go through 64 gateways or routers
        ' before it is destroyed, and the data packet
        ' cannot be fragmented.
        Dim options As New PingOptions(64, True)

        Console.WriteLine("Time to live: {0}", options.Ttl)
        Console.WriteLine("Don't fragment: {0}", options.DontFragment)

        ' Send the ping asynchronously.
        ' Use the waiter as the user token.
        ' When the callback completes, it can wake up this thread.
        pingSender.SendAsync(who, timeout, buffer, options, waiter)

        ' Prevent this example application from ending.
        ' A real application should do something useful
        ' when possible.
        'waiter.WaitOne()
        'MessageBox.Show("Ping example completed.")

    End Sub

    Public Shared Sub PingCompletedCallback(ByVal sender As Object, ByVal e As PingCompletedEventArgs)

        ' If the operation was canceled, display a message to the user.
        If e.Cancelled Then
            Console.WriteLine("Ping canceled.")

            ' Let the main thread resume. 
            ' UserToken is the AutoResetEvent object that the main thread 
            ' is waiting for.
            DirectCast(e.UserState, AutoResetEvent).[Set]()
        End If

        ' If an error occurred, display the exception to the user.
        If e.[Error] IsNot Nothing Then
            Console.WriteLine("Ping failed:")
            Console.WriteLine(e.[Error].ToString())

            ' Let the main thread resume. 
            DirectCast(e.UserState, AutoResetEvent).[Set]()

        End If

        Dim reply As PingReply = e.Reply

        DisplayReply(reply)

        ' Let the main thread resume.
        DirectCast(e.UserState, AutoResetEvent).[Set]()

    End Sub

    Public Shared Sub DisplayReply(ByVal reply As PingReply)

        If reply Is Nothing Then
            Return
        End If

        Console.WriteLine("ping status: {0}", reply.Status)
        If reply.Status = IPStatus.Success Then
            Console.WriteLine("Address: {0}", reply.Address.ToString())
            Console.WriteLine("RoundTrip time: {0}", reply.RoundtripTime)
            Console.WriteLine("Time to live: {0}", reply.Options.Ttl)
            Console.WriteLine("Don't fragment: {0}", reply.Options.DontFragment)
            Console.WriteLine("Buffer size: {0}", reply.Buffer.Length)
        End If

    End Sub

End Class


