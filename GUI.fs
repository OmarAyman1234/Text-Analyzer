module Gui

open System
open System.Windows.Forms

let createForm () : Form =
    let form = new Form(Text = "Text Analyzer", Width = 950, Height = 600)

    // Left: input, Right: results
    let input =
        new TextBox(Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill)
    let output =
        new TextBox(Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill)
    let split = new SplitContainer(Dock = DockStyle.Fill)
    split.Panel1.Controls.Add input
    split.Panel2.Controls.Add output

    // Top bar
    let loadBtn = new Button(Text = "Load .txt File", AutoSize = true)
    let analyzeBtn = new Button(Text = "Analyze", AutoSize = true)
    let clearBtn = new Button(Text = "Clear", AutoSize = true)
    let topLabel = new Label(Text = "Top words:", AutoSize = true, Margin = Padding(10, 8, 0, 0))
    let topN = new NumericUpDown(Minimum = 1M, Maximum = 100M, Value = 10M)

    let panel = new FlowLayoutPanel(Dock = DockStyle.Top, Height = 40)
    panel.Controls.Add(loadBtn :> Control)
    panel.Controls.Add(analyzeBtn :> Control)
    panel.Controls.Add(clearBtn :> Control)
    panel.Controls.Add(topLabel :> Control)
    panel.Controls.Add(topN :> Control)


    // Events
    loadBtn.Click.Add(fun _ ->
        use dialog = new OpenFileDialog(Filter = "Text files (*.txt)|*.txt")
        if dialog.ShowDialog() = DialogResult.OK then
            match FileHandler.loadFile dialog.FileName with
            | Ok text ->
                input.Text <- text.Replace("\r\n", "\n").Replace("\n", Environment.NewLine)
            | Error msg ->
                MessageBox.Show("Could not read file: " + msg) |> ignore)

    analyzeBtn.Click.Add(fun _ ->
        let result = Analyzer.analyze (int topN.Value) input.Text
        output.Text <- Analyzer.format result)

    clearBtn.Click.Add(fun _ ->
        input.Clear()
        output.Clear())

    form.Controls.Add split   // added first so it fills the remaining space
    form.Controls.Add panel
    form