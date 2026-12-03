module FileHandler

open System.IO

// Returns Ok text, or Error message if the file can't be read
let loadFile (path: string) : Result<string, string> =
    try
        Ok(File.ReadAllText path)
    with ex ->
        Error ex.Message