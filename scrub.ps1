Get-ChildItem -Recurse -Include *.cs | ForEach-Object {
    $text = Get-Content $_.FullName -Raw
    $newText = $text -replace 'sk-[A-Za-z0-9]{20,}', 'REDACTED_KEY_'
    if ($newText -ne $text) {
        Set-Content -Path $_.FullName -Value $newText
    }
}