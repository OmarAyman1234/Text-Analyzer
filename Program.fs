open System
open System.Windows.Forms

[<EntryPoint>]
[<STAThread>]
let main args =
    Application.EnableVisualStyles()
    Application.Run(Gui.createForm ())
    0